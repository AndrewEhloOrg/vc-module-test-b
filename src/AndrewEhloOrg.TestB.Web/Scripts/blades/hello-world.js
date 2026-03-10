angular.module('AndrewEhloOrg.TestB')
    .controller('AndrewEhloOrg.TestB.helloWorldController', ['$scope', 'AndrewEhloOrg.TestB.webApi', function ($scope, api) {
        var blade = $scope.blade;
        blade.title = 'TestB';

        blade.refresh = function () {
            api.get(function (data) {
                blade.title = 'TestB.blades.hello-world.title';
                blade.data = data.result;
                blade.isLoading = false;
            });
        };

        blade.refresh();
    }]);
