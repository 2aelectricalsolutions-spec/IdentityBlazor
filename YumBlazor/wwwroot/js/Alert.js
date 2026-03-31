window.showToaster = function (message, type) {

    if (type === "Success") {
        toastr.success(message);
    } else if (type === "Error") {
        toastr.error(message);
    }
}
window.showMessage = function (warning) {
    toastr.warning(warning);
}

//window.showWarning = () => {
//    toast.warning('Warning: Something might be wrong!', {
//        position: "top-right",
//        autoClose: 3000,
//    });
//};