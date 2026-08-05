var CheckStudent = function() {
    var studentName = document.getElementById("SinhVienThucHien").value;
    var mssv = document.getElementById("MaSoSinhVien").value;
    $.ajax({
        url: '/StudentSujects/CheckStudentInfo',
        data: { name: studentName, maSoSinhVien: mssv },
        type: 'POST',
        dataType: 'json',
        success: function (resData) {
            if (resData.isValid == false) {
                notify('error', 'Không tìm thấy thông tin sinh viên');
            } else {
                notify('success', 'tìm thấy thông tin sinh viên');
            }
        },
        error: function () {
            notify('error', 'Lỗi toàn vẹn dữ liệu');
        }
    })
};

var CheckTeacher = function() {
    var teacherName = document.getElementById("GVHD").value;
    var teacherEmail = document.getElementById("email").value;
    var teacherPhone = document.getElementById("phone").value;
    $.ajax({
        url: '/StudentSujects/CheckTeacherInfo',
        data: { name: teacherName, email: teacherEmail, phone: teacherPhone },
        type: 'POST',
        dataType: 'json',
        success: function (resData) {
            if (resData.isValid == false) {
                notify('error', 'Không tìm thấy thông tin giảng viên');
            } else {
                notify('success', 'tìm thấy thông tin giảng viên');
            }
        },
        error: function () {
            notify('error', 'Lỗi toàn vẹn dữ liệu');
        }
    })
};

var FindStudent = function () {
    debugger;
    var Namestudent = document.getElementById("HoTenTV").value;
    var mssvtv = document.getElementById("MSSVTV").value;
    $.ajax({
        url: '/StudentSujects/FindStudent',
        data: { hovatenthanhvien: Namestudent, masosinhvientv: mssvtv },
        type: 'POST',
        dataType: 'json',
        success: function (resData) {
            if (resData.isValid == false) {
                notify('error', 'Không tìm thấy thông tin sinh viên');
            } else {
                document.getElementById("DienThoai").value = resData.SDT;
                document.getElementById("Email").value = resData.email;
            }
        },
        error: function () {
            notify('error', 'Lỗi toàn vẹn dữ liệu');
        }
    })
};

var getInforStudent = function (id) {
    $.ajax({
        url: '/StudentSujects/GetInfoStudent',
        data: { id: id},
        type: 'POST',
        dataType: 'json',
        success: function (resData) {
            if (resData.isValid == false) {
                notify('error', 'Không tìm thấy thông tin sinh viên');
            } else {
                document.getElementById("evaluateName").value = resData.hovaten;
                document.getElementById("evaluateMSSV").value = resData.mssv;
                document.getElementById("idchitietdetaisinhvien").value = id;
            }
        },
        error: function () {
            notify('error', 'Lỗi toàn vẹn dữ liệu');
        }
    })
};

var ReloadTableThanhVien = function (id) {
    $('#studentDetail').submit(function (evt) {
        evt.preventDefault();
    });
    $.ajax({
        type: 'POST',
        url: '/StudentSujects/ThanhVienDeTai',
        data: { id: id },
        success: function (data) {
            $('#thanhviendetaisv_div').html(data);
        },
        error: function () {
            alert("Lỗi lấy danh sách thành viên");
        }
    })
};

var EvaluateStudent = function (dtid) {
    $('#studentDetail').submit(function (evt) {
        evt.preventDefault();
    });
    var actionLink = window.location.href;
    var id = document.getElementById("idchitietdetaisinhvien").value;
    var evaluate = document.getElementById("evaluate").value;
    var point = document.getElementById("point").value;
    try {
        $.ajax({
            url: '/StudentSujects/Evaluate',
            data: { id: id, diem: point, danhgia: evaluate, url: actionLink },
            type: 'POST',
            dataType: 'json',
            success: function (resData) {
                if (resData.isValid == false) {
                    notify('error', 'Không tìm thấy thông tin sinh viên');
                    $("#danhgiathanhvien").hide();
                    $(".danhgia").hide();
                } else {
                    ReloadTableThanhVien(dtid);
                }
            },
            error: function () {
                notify('error', 'Lỗi toàn vẹn dữ liệu');
                $("#danhgiathanhvien").hide();
                $(".danhgia").hide();
            }
        })
        return false;
    }catch (ex) {
        console.log(ex)
    } 
};

var SdtAccept = function (iddt) {
    $.ajax({
        type: 'POST',
        data: { id: iddt },
        dataType: 'json',
        url: '/SdtSubjectNewRegis/AcceptSubject',
        success: function (resdata) {
            if (resdata.status == true) {
                notify('success', 'Duyệt thành công');
                window.location = resdata.url;
            } else {
                notify('error', 'Lỗi toàn vẹn dữ liệu');
            }
        },
        error: function () {
            notify('error', 'Server lỗi!');
        }
    })
}

var GuiDuyetDeTai = function (dtid) {
    $('#formMain').submit(function (evt) {
        evt.preventDefault();
    });
    $.ajax({
        type: 'POST',
        data: { id: dtid },
        dataType: 'json',
        url: '/TeacherSubjectPersonal/SendToAdmin',
        success: function (resdata) {
            if (resdata.status == true) {
                notify('success', 'Gửi duyệt thành công');
                setTimeout(function () { window.location = "/giang-vien/de-tai-ca-nhan"; }, 1500);
            } else {
                notify('error', 'Lỗi toàn vẹn dữ liệu');
            }
        },
        error: function () {
            notify('error', 'Server lỗi!');
        }
    })
}

var FindTeacher = function () {
    var hoten = document.getElementById('HoTenTV').value;
    var magv = document.getElementById('MaNV').value;
    $.ajax({
        type: 'POST',
        data: { hotenGV: hoten, maNV: magv },
        dataType: 'json',
        url: '/TeacherSubjectPersonal/FindTeacher',
        success: function (resdata) {
            if (resdata.status == true) {
                document.getElementById('EmailGVTV').value = resdata.email;
                document.getElementById('DienThoai').value = resdata.sdt;
            } else {
                notify('error', 'Không tìm thấy thông tin giảng viên');
            }
        },
        error: function () {
            notify('error', 'Server lỗi!');
        }
    })
}

var addMemberDTGV = function () {
    var HoTenTV = document.getElementById('HoTenTV').value;
    var maNV = document.getElementById('MaNV').value;
    var DeTaiID = document.getElementById('DeTaiID').value;
    var SoThangLamViec = document.getElementById('SoThangLamViec').value;
    var vaiTroID = document.getElementById('VaiTroID').value;
    $.ajax({
        type: 'POST',
        data: { HoTenTV: HoTenTV, maNV: maNV, DeTaiID: DeTaiID, SoThangLamViec: SoThangLamViec, vaiTroID: vaiTroID },
        dataType: 'json',
        url: '/TeacherSubjectPersonal/MemberSubjectAdd',
        success: function (resdata) {
            if (resdata.status == true) {
                notify('success', 'Thành công');
                setTimeout(function () { window.location = resdata.url; }, 1500);
            } else {
                notify('error', 'Lỗi toàn vẹn dữ liệu');
                setTimeout(function () { window.location = resdata.url; }, 1500);
            }
        },
        error: function () {
            notify('error', 'Server lỗi!');
        }
    })
}

var GuiDuyetDeTaiSV = function (dtsv) {
    $('#studentDetail').submit(function (evt) {
        evt.preventDefault();
    });
    $.ajax({
        type: 'POST',
        data: { id: dtsv },
        dataType: 'json',
        url: '/SdtSubjectNewRegis/SendToAdmin',
        success: function (resdata) {
            if (resdata.status == true) {
                notify('success', 'Gửi duyệt thành công');
                setTimeout(function () { window.location = "/sinh-vien/de-tai-ca-nhan"; }, 1500);
            } else {
                notify('error', 'Lỗi toàn vẹn dữ liệu');
            }
        },
        error: function () {
            notify('error', 'Server lỗi!');
        }
    })
}

var SendMailSK = function () {
    loadingform();
    var evid = document.getElementById('evIDGM').value;
    var nganhid = document.getElementById('NganhGuiMail').value;
    var chuyennganhid = document.getElementById('ChuyenNganhGuiMail').value;
    $.ajax({
        type: 'POST',
        data: { id: evid, nganh: nganhid, chuyennganh: chuyennganhid },
        dataType: 'json',
        url: '/Plans/MoiThamGia',
        success: function (resdata) {
            if (resdata.rp == true) {
                notify('success', 'Gửi thành công');
                unloadingform();
            } else {
                notify('error', 'Lỗi toàn vẹn dữ liệu');
                unloadingform();
            }
        },
        error: function () {
            notify('error', 'Server lỗi!');
            unloadingform();
        }
    })
}

var CheckMonHoc = function () {
    loadingform();
    var ma = document.getElementById('CheckMaMonHoc').value;
    $.ajax({
        type: 'POST',
        data: { MaMonHoc: ma },
        dataType: 'json',
        url: '/HocPhan/FindMonHoc',
        success: function (resdata) {
            if (resdata.rp == true) {
                document.getElementById('TenHocPhan').value = resdata.tenmh;
                document.getElementById('MonHocID').value = resdata.idmh;
                unloadingform();
            } else {
                notify('error', 'Không tìm thấy môn học');
                unloadingform();
            }
        },
        error: function () {
            notify('error', 'Server lỗi!');
            unloadingform();
        }
    })
}

var TimThongTinGV = function () {
    loadingform();
    var ma = document.getElementById('CheckGiangVien').value;
    $.ajax({
        type: 'POST',
        data: { MaGV: ma },
        dataType: 'json',
        url: '/HocPhan/TimGiangVien',
        success: function (resdata) {
            if (resdata.rp == true) {
                document.getElementById('HoVaTenChuNhiem').value = resdata.HoVaTen;
                document.getElementById('ChuNhiemID').value = resdata.ID;
                unloadingform();
            } else {
                notify('error', 'Không tìm thấy giảng viên');
                unloadingform();
            }
        },
        error: function () {
            notify('error', 'Server lỗi!');
            unloadingform();
        }
    })
}

var GetThongTinSinhVien = function () {
    debugger;
    loadingform();
    var ma = document.getElementById('KeywordFind').value;
    $.ajax({
        type: 'POST',
        data: { keyword: ma },
        dataType: 'json',
        url: '/HocPhan/FindSinhVien',
        success: function (resdata) {
            document.getElementById('svid').value = resdata.ID;
            document.getElementById('HVTSV').value = resdata.HoVaLen;
            document.getElementById('EMSV').value = resdata.Email;
            document.getElementById('MSSV').value = resdata.MaSoSinhVien;
            unloadingform();
        },
        error: function () {
            notify('error', 'Không tìm thấy sinh viên!');
            unloadingform();
        }
    })
}

