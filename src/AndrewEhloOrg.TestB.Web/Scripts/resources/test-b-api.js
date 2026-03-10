angular.module('AndrewEhloOrg.TestB')
    .factory('AndrewEhloOrg.TestB.webApi', ['$resource', function ($resource) {
        return $resource('api/test-b');
    }]);
