function reloadSuKien() {
    var ngay = document.getElementById("changeDate").value;;
    $.ajax({
        url: '/Home/SuKienTrongNgay',
        type: 'POST',
        data: { ngay: ngay },
        dataType: 'html',
        success: function (result) {
            $('#EventTrongNgay').html(result);
            unloadingform();
        },
        error: function () {
            unloadingform();
            alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
        }
    })       
}