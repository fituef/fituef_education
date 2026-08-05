
var OpenModalReject = function () {
    $("#khongduyet").show();
    $(".lidokhongduyet").show();
}

var CloseModalReject = function () {
    $("#khongduyet").hide();
    $(".lidokhongduyet").hide();
    document.getElementById("lydokhongduyetdetai").value = null;
}

rejectSubject = form => {
    try {
        $.ajax({
            type: 'POST',
            url: '/SdtSubjectNewRegis/RejectSubject',
            data: new FormData(form),
            contentType: false,
            processData: false,
            success: function (res) {
                if (res.isValid == false) {
                    notify('error', 'Lỗi toàn vẹn dữ liệu');
                    $("#khongduyet").hide();
                    $(".lidokhongduyet").hide();
                }
                else {
                    window.location = "/sinh-vien/danh-sach-de-tai";
                }
            },
            error: function (err) {
                console.log(err)
            }
        })
        //to prevent default form submit event
        return false;
    } catch (ex) {
        console.log(ex)
    }
}
jQueryAjaxUpdate = form => {
    try {
        $.ajax({
            type: 'POST',
            url: form.action,
            data: new FormData(form),
            contentType: false,
            processData: false,
            success: function () {
                $('#form-modal').modal('hide');
            },
            error: function (err) {
                console.log(err)
            }
        })
    } catch (ex) {
        console.log(ex)
    }
}