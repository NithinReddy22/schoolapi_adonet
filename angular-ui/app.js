var app = angular.module('schoolApp', ['ngRoute']);

app.config(function($routeProvider, $httpProvider) {
    $routeProvider
        .when('/login', {
            templateUrl: 'views/login.html',
            controller: 'LoginController'
        })
        .when('/dashboard', {
            templateUrl: 'views/dashboard.html',
            controller: 'DashboardController'
        })
        .otherwise({
            redirectTo: '/login'
        });
    
    // Add JWT token to all requests
    $httpProvider.interceptors.push('authInterceptor');
});

app.factory('authInterceptor', function($q, $window) {
    return {
        request: function(config) {
            var token = localStorage.getItem('token');
            if (token) {
                config.headers.Authorization = 'Bearer ' + token;
            }
            return config;
        },
        responseError: function(rejection) {
            if (rejection.status === 401) {
                localStorage.removeItem('token');
                localStorage.removeItem('role');
                window.location.hash = '/login';
            }
            return $q.reject(rejection);
        }
    };
});

app.factory('AuthService', function($http) {
    var apiUrl = 'http://localhost:5092/api';
    
    return {
        login: function(credentials) {
            return $http.post(apiUrl + '/Auth/login', credentials);
        },
        register: function(userData) {
            return $http.post(apiUrl + '/Auth/register', userData);
        },
        isAuthenticated: function() {
            return localStorage.getItem('token') !== null;
        },
        getRole: function() {
            return localStorage.getItem('role');
        }
    };
});

app.factory('StudentService', function($http) {
    var apiUrl = 'http://localhost:5092/api';
    
    return {
        getAll: function() {
            return $http.get(apiUrl + '/Student');
        },
        create: function(student) {
            return $http.post(apiUrl + '/Student', student);
        },
        delete: function(id) {
            return $http.delete(apiUrl + '/Student/' + id);
        }
    };
});

app.controller('LoginController', function($scope, $location, AuthService) {
    $scope.credentials = { email: '', password: '' };
    $scope.message = '';
    
    $scope.login = function() {
        AuthService.login($scope.credentials).then(function(response) {
            localStorage.setItem('token', response.data.token);
            localStorage.setItem('role', response.data.role);
            $location.path('/dashboard');
        }).catch(function(error) {
            $scope.message = error.data || 'Login failed';
        });
    };
});

app.controller('DashboardController', function($scope, $location, AuthService, StudentService) {
    $scope.role = AuthService.getRole();
    $scope.students = [];
    $scope.newStudent = { name: '', age: '', course: '' };
    $scope.message = '';
    
    function loadStudents() {
        StudentService.getAll().then(function(response) {
            $scope.students = response.data;
        }).catch(function(error) {
            console.error('Failed to load students', error);
            if (error.status === 401) {
                $location.path('/login');
            }
        });
    }
    
    loadStudents();
    
    $scope.logout = function() {
        localStorage.removeItem('token');
        localStorage.removeItem('role');
        $location.path('/login');
    };
    
    $scope.addStudent = function() {
        if (!$scope.newStudent.name || !$scope.newStudent.age || !$scope.newStudent.course) {
            $scope.message = 'Please fill all fields';
            return;
        }
        
        StudentService.create($scope.newStudent).then(function() {
            $scope.message = 'Student added successfully';
            $scope.newStudent = { name: '', age: '', course: '' };
            loadStudents();
        }).catch(function(error) {
            $scope.message = error.data || 'Failed to add student';
        });
    };
    
    $scope.deleteStudent = function(id) {
        if (confirm('Are you sure?')) {
            StudentService.delete(id).then(function() {
                loadStudents();
            }).catch(function(error) {
                $scope.message = 'Failed to delete student';
            });
        }
    };
});