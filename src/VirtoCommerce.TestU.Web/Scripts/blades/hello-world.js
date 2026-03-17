angular.module('VirtoCommerce.TestU')
    .controller('VirtoCommerce.TestU.helloWorldController', ['$scope', 'VirtoCommerce.TestU.webApi', function ($scope, api) {
        var blade = $scope.blade;
        blade.title = 'TestU';

        blade.refresh = function () {
            api.get(function (data) {
                blade.title = 'TestU.blades.hello-world.title';
                blade.data = data.result;
                blade.isLoading = false;
            });
        };

        blade.refresh();
    }]);
