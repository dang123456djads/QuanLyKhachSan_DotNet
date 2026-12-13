# Hàm dùng chung: bỏ chuỗi và chú thích trong 1 dòng C#
def strip_line(s):
    """Bỏ chuỗi và chú thích để đếm ngoặc / tìm lời gọi cho chuẩn."""
    out = []; i = 0; n = len(s)
    while i < n:
        c = s[i]
        if s.startswith('//', i): break
        if c == '"' or (c in '$@' and i + 1 < n and s[i+1] == '"') or s.startswith('$@"', i) or s.startswith('@$"', i):
            j = s.index('"', i) + 1
            verb = '@' in s[i:j]
            while j < n:
                if s[j] == '\\' and not verb: j += 2; continue
                if s[j] == '"':
                    if verb and j + 1 < n and s[j+1] == '"': j += 2; continue
                    break
                j += 1
            out.append('""'); i = j + 1; continue
        if c == "'" and i + 2 < n:
            j = i + 1
            if s[j] == '\\': j += 1
            j += 1
            if j < n and s[j] == "'": out.append("' '"); i = j + 1; continue
        out.append(c); i += 1
    return ''.join(out)

