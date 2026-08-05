function DangBaiTuyenDung(id) {
    loadingform();
    $.ajax({
        url: '/Recruitment/DangTinTuyenDung',
        type: 'POST',
        data: { id: id },
        dataType: 'html'
    })
    .success(function (result) {
        unloadingform();
        window.location.reload();
    })
    .error(function (xhr, status) {
        unloadingform();
        alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
    })
}