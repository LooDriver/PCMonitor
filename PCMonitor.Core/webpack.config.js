const path = require('path');

module.exports = {
    mode: 'development',

    entry: './wwwroot/js/main.js',

    output: {
        path: path.resolve(__dirname, 'wwwroot/js/dist'),
        filename: 'main_bundle.js'
    },

    resolve: {
        extensions: ['.js']
    }
};