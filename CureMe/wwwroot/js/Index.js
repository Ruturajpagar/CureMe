var latitude;
var longitude;

// Function to get current location and store the latitude and longitude in global variables
function getCurrentLocation() {
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(function (position) {
            latitude = position.coords.latitude;
            longitude = position.coords.longitude;
        }, function () {
            alert("Geolocation not supported or permission denied.");
        });
    } else {
        alert("Geolocation not supported by this browser.");
    }
}

// Function to handle the redirection
function showNearestDoctors(category) {
    if (category && latitude && longitude) {
        // Construct the URL dynamically with categories, latitude, and longitude
        var url = '/DoctorsList/DoctorsList?categories=' + encodeURIComponent(category)
            + '&latitude=' + latitude
            + '&longitude=' + longitude;

        // Redirect the user to the constructed URL
        window.location.href = url;
    } else if (category) {
        var url = '/DoctorsList/DoctorsList?categories=' + encodeURIComponent(category);

        // Redirect the user to the constructed URL
        window.location.href = url;
    } else if (latitude && longitude) {
        var url = '/DoctorsList/DoctorsList?'
            + 'latitude=' + latitude
            + '&longitude=' + longitude;

        // Redirect the user to the constructed URL
        window.location.href = url;
    } else {
        var url = '/DoctorsList/DoctorsList';
        window.location.href = url;
    }
}

// Call getCurrentLocation on page load to get the user's location
window.onload = function () {
    getCurrentLocation();
};
