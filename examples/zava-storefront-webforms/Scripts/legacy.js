function zavaLegacyImageFallback(image) {
    image.onerror = null;
    image.src = "data:image/gif;base64,R0lGODlhAQABAIABAMzMzAAAACH5BAEAAAEALAAAAAABAAEAAAICTAEAOw==";
    image.alt = image.alt + " image unavailable";
}
