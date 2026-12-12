setTimeout(function () {
    $(".alert-success, .alert-danger").fadeOut("slow", function () {
        $(this).alert('close');
    });
}, 5000);