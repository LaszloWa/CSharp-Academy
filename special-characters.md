# Special Characters

## Verbatim String

A **verbatim string** (`@"..."`) treats backslashes literally and can span multiple lines, so it's handy for file paths and regexes, but quotes must still be escaped by doubling them (`""`). 

## Raw String Literal

A **raw string literal** (`"""..."""`, C# 11+) needs no escaping at all, even for quotes and braces, so use it for embedded JSON, XML, SQL, or any multi-line text that contains lots of special characters.
