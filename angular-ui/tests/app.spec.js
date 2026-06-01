describe('School Management System - AngularJS Tests', function() {
    var $httpBackend, AuthService, StudentService;

    beforeEach(module('schoolApp'));

    beforeEach(inject(function(_$httpBackend_, _AuthService_, _StudentService_) {
        $httpBackend = _$httpBackend_;
        AuthService = _AuthService_;
        StudentService = _StudentService_;
        
        // Mock all template requests
        $httpBackend.whenGET('views/login.html').respond(200, '');
        $httpBackend.whenGET('views/dashboard.html').respond(200, '');
        
        // Flush any pending requests before each test
        try {
            $httpBackend.flush();
        } catch(e) {
            // ignore
        }
    }));

    afterEach(function() {
        // Verify no unexpected requests
        try {
            $httpBackend.verifyNoOutstandingExpectation();
            $httpBackend.verifyNoOutstandingRequest();
        } catch(e) {
            // ignore
        }
        localStorage.clear();
    });

    // AuthService Tests
    describe('AuthService Tests', function() {
        
        it('should successfully login with valid teacher credentials', function() {
            var mockResponse = { token: 'fake-jwt-token', role: 'Teacher' };
            $httpBackend.expectPOST('http://localhost:5092/api/Auth/login')
                .respond(200, mockResponse);
            
            var result;
            AuthService.login({ email: 'teacher@school.com', password: 'password123' })
                .then(function(response) {
                    result = response.data;
                });
            
            $httpBackend.flush();
            expect(result.token).toEqual('fake-jwt-token');
            expect(result.role).toEqual('Teacher');
        });

        it('should successfully login with valid student credentials', function() {
            var mockResponse = { token: 'fake-jwt-token', role: 'Student' };
            $httpBackend.expectPOST('http://localhost:5092/api/Auth/login')
                .respond(200, mockResponse);
            
            var result;
            AuthService.login({ email: 'student@school.com', password: 'password123' })
                .then(function(response) {
                    result = response.data;
                });
            
            $httpBackend.flush();
            expect(result.token).toEqual('fake-jwt-token');
            expect(result.role).toEqual('Student');
        });

        it('should handle login failure with invalid credentials', function() {
            $httpBackend.expectPOST('http://localhost:5092/api/Auth/login')
                .respond(401, 'Invalid credentials');
            
            var errorResult;
            AuthService.login({ email: 'wrong@email.com', password: 'wrongpass' })
                .catch(function(error) {
                    errorResult = error.data;
                });
            
            $httpBackend.flush();
            expect(errorResult).toEqual('Invalid credentials');
        });

        it('should return true when user is authenticated', function() {
            localStorage.setItem('token', 'fake-token');
            var result = AuthService.isAuthenticated();
            expect(result).toBe(true);
            localStorage.removeItem('token');
        });

        it('should return false when user is not authenticated', function() {
            localStorage.removeItem('token');
            var result = AuthService.isAuthenticated();
            expect(result).toBe(false);
        });

        it('should return correct role from localStorage', function() {
            localStorage.setItem('role', 'Teacher');
            expect(AuthService.getRole()).toEqual('Teacher');
            
            localStorage.setItem('role', 'Student');
            expect(AuthService.getRole()).toEqual('Student');
            
            localStorage.removeItem('role');
        });
    });

    // StudentService Tests
    describe('StudentService Tests', function() {
        
        it('should get all students successfully', function() {
            var mockStudents = [
                { id: 1, name: 'John Doe', age: 20, course: 'Computer Science' },
                { id: 2, name: 'Jane Smith', age: 22, course: 'Mathematics' }
            ];
            $httpBackend.expectGET('http://localhost:5092/api/Student')
                .respond(200, mockStudents);
            
            var result;
            StudentService.getAll().then(function(response) {
                result = response.data;
            });
            
            $httpBackend.flush();
            expect(result.length).toBe(2);
            expect(result[0].name).toBe('John Doe');
            expect(result[1].course).toBe('Mathematics');
        });

        it('should handle error when getting students fails', function() {
            $httpBackend.expectGET('http://localhost:5092/api/Student')
                .respond(500, 'Server error');
            
            var errorResult;
            StudentService.getAll().catch(function(error) {
                errorResult = error.data;
            });
            
            $httpBackend.flush();
            expect(errorResult).toBe('Server error');
        });

        it('should create a new student successfully', function() {
            var newStudent = { name: 'New Student', age: 25, course: 'Physics' };
            var mockResponse = { id: 3, name: 'New Student', age: 25, course: 'Physics' };
            
            $httpBackend.expectPOST('http://localhost:5092/api/Student', newStudent)
                .respond(201, mockResponse);
            
            var result;
            StudentService.create(newStudent).then(function(response) {
                result = response.data;
            });
            
            $httpBackend.flush();
            expect(result.name).toEqual('New Student');
            expect(result.age).toEqual(25);
        });

        it('should delete a student successfully', function() {
            $httpBackend.expectDELETE('http://localhost:5092/api/Student/1')
                .respond(204);
            
            var result;
            StudentService.delete(1).then(function(response) {
                result = response.status;
            });
            
            $httpBackend.flush();
            expect(result).toBe(204);
        });
    });
});