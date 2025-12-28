"use strict";
const convert = (serverUri) => {
    switch (serverUri) {
        case 'download':
            return '/downloads/';
        case 'news':
            return '/news/';
        case 'docs':
            return '/docs/';
        default:
            return "/"
    }
}
const changePage = (uri) => {
    let file = convert(uri);
    window.location.replace(file);
}
const setPage = (uri) => {
    window.location.replace(uri);
}
const useExternalSources = (input) => {
    console.log("Vivate le opene source!");
}