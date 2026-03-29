window.showToaster = function (message, type) {

    if (type === "Success") {
        toastr.success(message);
    } else if (type === "Error") {
        toastr.error(message);
    }
}
