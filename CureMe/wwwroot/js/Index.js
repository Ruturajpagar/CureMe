var latitude;
var longitude;

function getCurrentLocation() {
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(function (position) {
            latitude = position.coords.latitude;
            longitude = position.coords.longitude;
        }, function () {
            //do nothing;
        });
    } else {
        alert("Geolocation not supported by this browser.");
    }
}

function showNearestDoctors(category) {
    if (category && latitude && longitude) {
        var url = '/DoctorsList/DoctorsList?categories=' + encodeURIComponent(category)
            + '&latitude=' + latitude
            + '&longitude=' + longitude;
            
        window.location.href = url;
    } else if (category) {
        var url = '/DoctorsList/DoctorsList?categories=' + encodeURIComponent(category);
        
        window.location.href = url;
    } else if (latitude && longitude) {
        var url = '/DoctorsList/DoctorsList?'
            + 'latitude=' + latitude
            + '&longitude=' + longitude;
            
        window.location.href = url;
    } else {
        var url = '/DoctorsList/DoctorsList';

        window.location.href = url;
    }
}

window.onload = function () {
    getCurrentLocation();
};
