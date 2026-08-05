namespace DMSFITUEF.Data
{
    public static class RoleHelper
    {
        private static readonly Dictionary<string, string> RoleDictionary = new()
        {
            { "AdminCNTT", "Quản trị hệ thống CNTT" },

            { "COURSE_MANAGER", "Quản lý học phần" },

            { "DOCUMENT_COORDINATOR", "Điều phối tài liệu học tập" },

            { "FACULTY_ADMIN", "Quản trị khoa" },

            { "FACULTY_DEAN", "Trưởng khoa" },

            { "FACULTY_VICE_DEAN", "Phó Trưởng khoa" },

            { "FACULTY_DEPARTMENT_HEAD", "Trưởng Bộ môn" },

            { "FACULTY_CHIEF_SECRETARY", "Chánh Văn phòng Khoa" },

            { "FACULTY_SECRETARY", "Thư ký Khoa" },

            { "FACULTY_ACADEMIC_AFFAIRS", "Chuyên viên Đào tạo" },

            { "FACULTY_STAFF", "Chuyên viên Khoa" },

            { "FACULTY_LECTURER", "Giảng viên" },

            { "FACULTY_ADJUNCT_LECTURER", "Giảng viên thỉnh giảng" },

            { "FACULTY_VIEWER", "Chỉ xem dữ liệu" }
        };

        /// <summary>
        /// Hiển thị tên tiếng Việt của một Role
        /// </summary>
        public static string GetRoleName(string? role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return string.Empty;

            role = role.Trim();

            return RoleDictionary.TryGetValue(role, out var displayName)
                ? displayName
                : role;
        }

        /// <summary>
        /// Hiển thị nhiều Role từ chuỗi phân tách bằng dấu phẩy
        /// Ví dụ:
        /// FACULTY_ADMIN,FACULTY_DEAN,FACULTY_LECTURER
        /// </summary>
        public static string GetRoleNames(string? roles)
        {
            if (string.IsNullOrWhiteSpace(roles))
                return string.Empty;

            return string.Join(", ",
                roles.Split(',', StringSplitOptions.RemoveEmptyEntries)
                     .Select(x => x.Trim())
                     .Distinct()
                     .Select(GetRoleName));
        }
    }
}
