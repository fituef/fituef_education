function loadingform() {
    $("#loading").show();
}

//LÝ LỊCH KHOA HỌC

function QuaTrinhDaoTaoPartial() {
    loadingform();
    $.ajax({
        url: '/TeacherProfilePartialView/QuaTrinhDaoTao',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#quatrinhdaotao_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}

function QuaTrinhDaoTaoPartial1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/QuaTrinhDaoTao',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#quatrinhdaotao_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function QuaTrinhCongTacPartial() {
    loadingform();
    $.ajax({
        url: '/TeacherProfilePartialView/QuaTrinhCongTac',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#quatrinhcongtac_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}

function QuaTrinhCongTacPartial1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/QuaTrinhCongTac',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#quatrinhcongtac_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}



function GetListCongTrinhNCKHQT() {
    loadingform();
    $.ajax({
        url: '/TeacherProfilePartialView/CongTrinhNghienCuuQuanTrong',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#_ss_3').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách công trình nghiên cứu khoa học quan trọng");
   })
}
//---------------------------------------------------------------------------------------------
function GetListCongTrinhNCKHQT1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/CongTrinhNghienCuuQuanTrong',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#_ss_3').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách công trình nghiên cứu khoa học quan trọng");
   })
}

function GetListBaiBaoKhoaHoc() {
    loadingform();
    $.ajax({
        url: '/UEFKetQuaNghienCuu/BaiBaoKhoaHoc',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#_bbkh').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách bài báo khoa học");
   })
}

function GetListBaiBaoKhoaHoc1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/BaiBaoKhoaHoc',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#_bbkh').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách bài báo khoa học");
   })
}
function GetListHoiNghiKhoaHoc() {
    loadingform();
    $.ajax({
        url: '/UEFKetQuaNghienCuu/HoiNghiKhoaHoc',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#_hnkh').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách hội nghị khoa học");
   })
}
function GetListHoiNghiKhoaHoc1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/HoiNghiKhoaHoc',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#_hnkh').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách hội nghị khoa học");
   })
}

function GetListDuAnCapTruong() {
    loadingform();
    $.ajax({
        url: '/UEFKetQuaNghienCuu/DuAnCapTruong',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#_dact').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách dự án cấp trường");
   })
}
function GetListDuAnCapTruong1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/DuAnCapTruong',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#_dact').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách dự án cấp trường");
   })
}

function GetListDuAnNgoaiTruong() {
    loadingform();
    $.ajax({
        url: '/UEFKetQuaNghienCuu/DuAnNgoaiTruong',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#_dant').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách dự án ngoài");
   })
}

function GetListDuAnNgoaiTruong1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/DuAnNgoaiTruong',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#_dant').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách dự án ngoài");
   })
}
function GetListSach() {
    loadingform();
    $.ajax({
        url: '/UEFKetQuaNghienCuu/KQSach',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#_sach').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách dự án sách");
   })
}

function GetListSach1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/KQSach',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#_sach').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách dự án sách");
   })
}


function GetListBangSangChe() {
    loadingform();
    $.ajax({
        url: '/UEFKetQuaNghienCuu/BangSangChe',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#_bsc').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách bằng sáng chế");
   })
}
function GetListBangSangChe1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/BangSangChe',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#_bsc').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách bằng sáng chế");
   })
}


function GetListHuongDanDaoTao() {
    loadingform();
    $.ajax({
        url: '/UEFKetQuaNghienCuu/HuongDanDaoTao',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#_hddt').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách hướng dẫn đào tạo");
   })
}

function GetListHuongDanDaoTao1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/HuongDanDaoTao',
        type: 'POST',
        data: { id: id },
        dataType: 'html'
    })
   .success(function (result) {
       $('#_hddt').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách hướng dẫn đào tạo");
   })
}
function GetListHopTacDoanhNghiep() {
    loadingform();
    $.ajax({
        url: '/UEFKetQuaNghienCuu/HopTacDoanhNghiep',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#_htdn').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách hợp tác doanh nghiệp");
   })
}

function GetListHopTacDoanhNghiep1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/HopTacDoanhNghiep',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#_htdn').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lấy danh sách hợp tác doanh nghiệp");
   })
}

function HoatDongNghienCuuPartial() {
    GetListCongTrinhNCKHQT();
    KetQuaNghienCuuPartial(); 
    loadingform();
    $.ajax({
        url: '/TeacherProfilePartialView/DeTaiDuAn',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#_ss_1').html(result);
       GetListBaiBaoKhoaHoc();
       unloadingform(); 
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lây danh sách đề tài dự án");
   })
}

//--------------------------------------------------------------------------------------
function HoatDongNghienCuuPartial1(id) {
    GetListCongTrinhNCKHQT1(id);
    KetQuaNghienCuuPartial1(id); 
    loadingform();
    $.ajax({
        url: '/Teachers/DeTaiDuAn',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#_ss_1').html(result);
       GetListBaiBaoKhoaHoc1(id);
       unloadingform(); 
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Lỗi lây danh sách đề tài dự án");
   })
}

function KetQuaNghienCuuPartial() {
    loadingform();
    $.ajax({
        url: '/TeacherProfilePartialView/HoatDongNghienCuu',
        type: 'POST',
        dataType: 'html'
    })
        .success(function (result) {
            $('#tabs_2').html(result);
            unloadingform();
        })
        .error(function (xhr, status) {
            unloadingform();
            alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
        })
}

function KetQuaNghienCuuPartial1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/HoatDongNghienCuu',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
        .success(function (result) {
            $('#tabs_2').html(result);
            unloadingform();
        })
        .error(function (xhr, status) {
            unloadingform();
            alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
        })
}

function ThongTinThemPartial() {
    loadingform();
    $.ajax({
        url: '/TeacherProfilePartialView/ThongTinThem',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#thongtinthem_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function HoatDongGiangDayPartial() {
    loadingform();
    $.ajax({
        url: '/TeacherProfilePartialView/HoatDongGiangDay',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#hoatdonggiangday_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}

function HoatDongGiangDayPartial1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/HoatDongGiangDay',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#hoatdonggiangday_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}


function ThongTinThemPartial1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/ThongTinThem',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#thongtinthem_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}

function DeTaiThamGiaPartial() {
    loadingform();
    $.ajax({
        url: '/TeacherProfilePartialView/DeTaiThamGia',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#detaithamgia_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function DeTaiThamGiaPartial1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/DeTaiThamGia',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#detaithamgia_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function HopDongPartial1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/HopDong',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#hopdong_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function ViecLamDoanhNghiep(id) {
    loadingform();
    $.ajax({
        url: '/HTDoanhNghiep/QuanLy',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#vieclam_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function XemLaiLyLichKhoaHocPartial() {
    loadingform();
    $.ajax({
        url: '/TeacherProfilePartialView/XemLaiLyLichKhoaHoc',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#xemlailylichkhoahoc_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function XemLaiLyLichKhoaHocPartial1(id) {
    loadingform();
    $.ajax({
        url: '/Teachers/XemLaiLyLichKhoaHoc',
        type: 'POST',
        data: {id:id},
        dataType: 'html'
    })
   .success(function (result) {
       $('#xemlailylichkhoahoc_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
} 
function OpenModal(id) {
    if (id == 1) {
        $("#chuyennganh").show();
        $(".addNew").show();
        $(".Update").hide();
    }
    else {
        $("#chuyennganh").hide();
        $(".addNew").hide();
    }
}
function OpenModalModifierChuyenNganh(cateid,id,_id)
{
    if (id != 0) {
        $("#chuyennganh").show();
        $(".Update").show();
        $(".addNew").hide();
        $("#CTID").val(_id);
        GetNganhKhoaHoc(cateid);
        GetChuyenNganhKhoaHoc(cateid,id);
    }
    else {
        $("#chuyennganh").hide();
        $(".Update").hide();
    }
}
function OpenModifier(id) {
    if (id == 1) {
        $("#chuyennganh").show();
        $(".Update").show();
        $(".addNew").hide();
    }
    else {
        $("#chuyennganh").hide();
    }
}


//THÔNG TN ĐỀ TÀI

function ThanhVienDeTaiPartial(id) {
    loadingform();
    $.ajax({
        url: '/TeacherSubjectPartialView/ThanhVienDeTai',
        type: 'POST',
        data: { id: id },
        dataType: 'html'
    })
   .success(function (result) {
       $('#thanhviendetai_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
} 
function DuKienCongBoPartial(id) {
    loadingform();
    $.ajax({
        url: '/TeacherSubjectPartialView/DuKienCongBo',
        type: 'POST',
        data: { id: id },
        dataType: 'html'
    })
   .success(function (result) {
       $('#dukiencongbodetai_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function BaoCaoGiuaKyPartial(id) {
    loadingform();
    $.ajax({
        url: '/TeacherSubjectPartialView/BaoCaoGiuaKy',
        type: 'POST',
        data: { id: id },
        dataType: 'html'
    })
   .success(function (result) {
       $('#tabs_2').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function BaoCaoCuoiKyPartial(id) {
    loadingform();
    $.ajax({
        url: '/TeacherSubjectPartialView/BaoCaoCuoiKy',
        type: 'POST',
        data: { id: id },
        dataType: 'html'
    })
   .success(function (result) {
       $('#tabs_3').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function ThanhLapHoiDongPartial(id) {
    loadingform();
    $.ajax({
        url: '/TeacherSubjectPartialView/GetHoiDongKhoaHoc',
        type: 'POST',
        data: { id: id },
        dataType: 'html'
    })
   .success(function (result) {
       $('#hoidongnghiemthu_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
} function QuanLyFileDeTai(id) {
    loadingform();
    $.ajax({
        url: '/TeacherSubjectPartialView/BienBanFileMem',
        type: 'POST',
        data: { id: id },
        dataType: 'html'
    })
   .success(function (result) {
       $('#quanlyfile_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function RutKhoiDeTaiPartial() {
    loadingform();
    $.ajax({
        url: '/TeacherSubjectPartialView/RutKhoiDeTai',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       $('#rutkhoidetai_div').html(result);
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function XemLaiDeTaiPartial(id) { 
    loadingform();
    $.ajax({
        url: '/TeacherSubjectPartialView/XemLaiDeTai',
        type: 'POST',
        data: { id: id },
        dataType: 'html'
    })
   .success(function (result) {
       $('#xemlaidetai_div').html(result); 
       unloadingform();
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}


//THỐNG KÊ BÁO CÁO
function ResearchMembersPartial() {
    loadingform();
    $.ajax({
        url: '/ManagementStatistic/ResearchMembers',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       unloadingform();
       $('#reportthanvien_div').html(result); 
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function ReportTeacherResearchPartial() {
    loadingform();
    $.ajax({
        url: '/ManagementStatistic/ReportTeacherResearch',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       unloadingform();
       $('#reportdetaigiangvien_div').html(result);
       
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}
function ReportStudentResearchPartial() {
    loadingform();
    $.ajax({
        url: '/ManagementStatistic/ReportStudentResearch',
        type: 'POST',
        dataType: 'html'
    })
   .success(function (result) {
       unloadingform();
       $('#reportdetaisinhvien_div').html(result); 
   })
   .error(function (xhr, status) {
       unloadingform();
       alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
   })
}

function ThanhVienKeHoachPartial(id) {
    loadingform();
    $.ajax({
        url: '/Plans/ThanhVien',
        type: 'POST',
        data: { id: id },
        dataType: 'html'
    })
        .success(function (result) {
            $('#thanhvienkehoach_div').html(result);
            unloadingform();
        })
        .error(function (xhr, status) {
            unloadingform();
            alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
        })
} 

function DanhSachSuKienPartial(id) {
    loadingform();
    $.ajax({
        url: '/Plans/DanhSachSuKien',
        type: 'POST',
        data: { planID: id },
        dataType: 'html'
    })
        .success(function (result) {
            $('#danhsachsukien_div').html(result);
            unloadingform();
        })
        .error(function (xhr, status) {
            unloadingform();
            alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
        })
}

function DanhGiaKeHoachPartial(planID) {
    loadingform();
    $.ajax({
        url: '/Plans/DanhGia',
        type: 'POST',
        data: { id: planID },
        dataType: 'html'
    })
        .success(function (result) {
            $('#danhgiakehoach_div').html(result);
            unloadingform();
        })
        .error(function (xhr, status) {
            unloadingform();
            alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
        })
}

function XemLaiKeHoachPartial(planID) {
    loadingform();
    $.ajax({
        url: '/Plans/XemLai',
        type: 'POST',
        data: { id: planID },
        dataType: 'html'
    })
        .success(function (result) {
            $('#xemlaikehoach_div').html(result);
            unloadingform();
        })
        .error(function (xhr, status) {
            unloadingform();
            alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
        })
}

function PhanChiaCongViecPartial(planID) {
    loadingform();
    $.ajax({
        url: '/Plans/CongViec',
        type: 'POST',
        data: { id: planID },
        dataType: 'html'
    })
        .success(function (result) {
            $('#danhsachphancong_div').html(result);
            unloadingform();
        })
        .error(function (xhr, status) {
            unloadingform();
            alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
        })
}

function FileKeHoachPartial(planID) {
    loadingform();
    $.ajax({
        url: '/Plans/FileKeHoach',
        type: 'POST',
        data: { id: planID },
        dataType: 'html'
    })
        .success(function (result) {
            $('#filekehoach_div').html(result);
            unloadingform();
        })
        .error(function (xhr, status) {
            unloadingform();
            alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
        })
}

function DanhSachSinhHoatLopPartial(lopID) {
    loadingform();
    $.ajax({
        url: '/STDLops/DSSinhHoatLop',
        type: 'POST',
        data: { LopID: lopID },
        dataType: 'html'
    })
    .success(function (result) {
        $('#danhsachsinhhoatlop_div').html(result);
        unloadingform();
    })
    .error(function (xhr, status) {
        unloadingform();
        alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
    })
}

function BatDauSinhHoatChuNhiem(shid,LopID) {
    loadingform();
    $.ajax({
        url: '/STDLops/BatDauSinhHoatLop',
        type: 'POST',
        data: { id: shid },
        dataType: 'json'
    })
        .success(function (result) {
            if (result.rp == true) {
                notify('success', 'Bắt đầu sinh hoạt lớp');
                DanhSachSinhHoatLopPartial(LopID);
                unloadingform();
            } else {
                notify('error', 'Lỗi không tìm thấy sinh hoạt lớp');
                unloadingform();
            }
        })
        .error(function (xhr, status) {
            unloadingform();
            notify('error', 'Server lỗi!');
        })
}

function DanhSachSVVangPartial(shlID) {
    loadingform();
    $.ajax({
        url: '/STDLops/SinhVienKhongThamGia',
        type: 'POST',
        data: { id: shlID },
        dataType: 'html'
    })
        .success(function (result) {
            $('#danhsachsvvang_div').html(result);
            unloadingform();
        })
        .error(function (xhr, status) {
            unloadingform();
            alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
        })
}

function HoanThanhSHL(shlID) {
    loadingform();
    $.ajax({
        url: '/STDLops/HoanThanhSHL',
        type: 'POST',
        data: { id: shlID },
        dataType: 'json'
    })
        .success(function (result) {
            if (result.rp == true) {
                unloadingform();
                notify('success', 'Hoàn thành sinh hoạt lớp');
                setTimeout(function () { window.location = result.url; }, 1500);
            } else {
                unloadingform();
                notify('error', 'Lỗi toàn vẹn dữ liệu');
            }
        })
        .error(function (xhr, status) {
            unloadingform();
            notify('error', 'Server lỗi!');
        })
}

function DiemDanhSHL(shlID) {
    loadingform();
    $.ajax({
        url: '/STDLops/DiemDanh',
        type: 'POST',
        data: { id: shlID },
        dataType: 'json'
    })
        .success(function (result) {
            if (result.rp == true) {
                unloadingform();
                notify('success', 'Điểm danh thành công');
                setTimeout(function () { window.location = result.url; }, 1500);
            } else {
                unloadingform();
                notify('error', 'Lỗi toàn vẹn dữ liệu');
            }
        })
        .error(function () {
            unloadingform();
            notify('error', 'Server lỗi!');
        })
}

function DanhSachPhanHoiSinhHoatLopPartial(shlID) {
    loadingform();
    $.ajax({
        url: '/STDLops/DSPhanHoiSHL',
        type: 'POST',
        data: { id: shlID },
        dataType: 'html'
    })
        .success(function (result) {
            $('#danhsachphanhoi_div').html(result);
            unloadingform();
        })
        .error(function (xhr, status) {
            unloadingform();
            alert("Đã xảy ra lỗi! Vui lòng thử lại sau.");
        })
}