function encrypt(text) {
    return btoa(text);   // Base64 encoding
}

function decrypt(text) {
    return atob(text);
}
