import re
import time
from html import unescape
from http.cookiejar import CookieJar
from urllib.error import URLError
from urllib.parse import quote, urlencode
from urllib.request import HTTPCookieProcessor, build_opener


BASE_URL = "http://127.0.0.1:5080"
browser = build_opener(HTTPCookieProcessor(CookieJar()))


def request(path, fields=None):
    data = urlencode(fields).encode() if fields is not None else None
    with browser.open(BASE_URL + quote(path, safe="/?=&%"), data=data, timeout=5) as response:
        return unescape(response.read().decode())


def post(path, page, **fields):
    token = re.search(r'name="__RequestVerificationToken"[^>]+value="([^"]+)"', page)
    assert token, f"Missing antiforgery token for {path}"
    return request(path, {**fields, "__RequestVerificationToken": token[1]})


def active_loans():
    dashboard = request("/")
    count = re.search(r"<dt>Активни заеми</dt>\s*<dd>(\d+)</dd>", dashboard)
    assert count, "The dashboard did not render at /"
    return int(count[1])


for attempt in range(30):
    try:
        before = active_loans()
        break
    except URLError as error:
        if attempt == 29:
            raise RuntimeError("The web app did not become ready") from error
        time.sleep(1)

catalog = request("/Books?search=Пипи&genreId=2&onlyAvailable=true&sort=year")
assert 'href="/Books/Details/3"' in catalog
assert 'href="/Books/Details/2"' not in catalog
assert re.search(r'<option value="2" selected', catalog)
assert re.search(r'<option value="year" selected', catalog)
assert re.search(r'name="onlyAvailable"[^>]+checked', catalog)
assert 'href="/Books/Details/2"' not in request("/Books?genreId=2&onlyAvailable=true")
assert 'href="/Books/Details/2"' in request("/Books?genreId=2")

form = request("/Loans/Create?bookId=10")
assert re.search(r'<option(?=[^>]+value="10")(?=[^>]+selected)[^>]*>', form)
active = post("/Loans/Create", form, BookId=10, ReaderId=4)
assert active_loans() == before + 1
assert "2 от 3" in request("/Books?search=Мечо")
assert "Петър Георгиев" in request("/Loans?filter=Overdue")

row = next(row for row in re.findall(r"<tr[^>]*>.*?</tr>", active, re.S)
           if 'href="/Books/Details/10"' in row)
action = re.search(r'<form[^>]+action="([^"]+)"', row)
assert action, "No return form for newly borrowed book"
post(action[1], row, filter="Active")
assert active_loans() == before
assert "3 от 3" in request("/Books?search=Мечо")
assert 'href="/Books/Details/10"' not in request("/Loans?filter=Active")
assert 'href="/Books/Details/10"' in request("/Loans?filter=All")
