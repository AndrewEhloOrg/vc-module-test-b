// Call this to register your module to main application
var moduleName = 'AndrewEhloOrg.TestB';

if (AppDependencies !== undefined) {
    AppDependencies.push(moduleName);
}

angular.module(moduleName, [])
    .config(['$stateProvider',
        function ($stateProvider) {
            $stateProvider
                .state('workspace.TestBState', {
                    url: '/test-b',
                    templateUrl: '$(Platform)/Scripts/common/templates/home.tpl.html',
                    controller: [
                        'platformWebApp.bladeNavigationService',
                        function (bladeNavigationService) {
                            var newBlade = {
                                id: 'blade1',
                                controller: 'AndrewEhloOrg.TestB.helloWorldController',
                                template: 'Modules/$(AndrewEhloOrg.TestB)/Scripts/blades/hello-world.html',
                                isClosingDisabled: true,
                            };
                            bladeNavigationService.showBlade(newBlade);
                        }
                    ]
                });
        }
    ])
    .run(['platformWebApp.mainMenuService', '$state',
        function (mainMenuService, $state) {
            //Register module in main menu
            var menuItem = {
                path: 'browse/test-b',
                icon: 'fa fa-cube',
                title: 'TestB',
                priority: 100,
                action: function () { $state.go('workspace.TestBState'); },
                permission: 'test-b:access',
            };
            mainMenuService.addMenuItem(menuItem);
        }
    ]);
