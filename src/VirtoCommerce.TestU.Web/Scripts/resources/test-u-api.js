angular.module('VirtoCommerce.TestU')
    .factory('VirtoCommerce.TestU.webApi', ['$resource', function ($resource) {
        return $resource('api/test-u');
    }]);
