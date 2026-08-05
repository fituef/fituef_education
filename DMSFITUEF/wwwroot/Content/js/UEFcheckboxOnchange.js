var user = {
    init: function () {
        user.registerEvent();
    },
    registerEvent: function () {
        $('.Fit-UEFCB').off('change').on('change', function (e) {
            e.preventDefault();
            var cbx = $(this);
            var id = cbx.data('id');
            debugger;
            $.ajax({
                url: "/STDLops/CheckInSinhVien",
                data: { id: id },
                dataType: "json",
                type: "POST",
                success: function (recData) {
                    if (recData.rp == false) {
                        notify("error", "Lỗi toàn vẹn dữ liệu!");
                    }
                },
                error: function () { alert('Server lỗi'); }
            });
        });
    }
}
user.init();