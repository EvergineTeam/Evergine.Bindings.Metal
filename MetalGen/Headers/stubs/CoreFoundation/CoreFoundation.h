#pragma once
#include <cstdint>
#define CF_EXPORT extern "C"
typedef const void* CFTypeRef; typedef const struct __CFString* CFStringRef; typedef double CFTimeInterval; typedef const struct __CFArray* CFArrayRef; typedef const struct __CFDictionary* CFDictionaryRef;
#define CFSTR(x) ((CFStringRef)(x))
