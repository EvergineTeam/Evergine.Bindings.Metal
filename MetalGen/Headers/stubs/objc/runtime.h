#pragma once
typedef struct objc_selector* SEL; typedef struct objc_class* Class; struct objc_object { Class isa; }; typedef struct objc_object* id; typedef struct objc_method* Method; typedef struct objc_protocol Protocol; typedef void (*IMP)(void);
extern "C" { SEL sel_registerName(const char*); Class objc_lookUpClass(const char*); Protocol* objc_getProtocol(const char*); void* objc_getClass(const char*); void* object_getClass(const void*); Method class_getInstanceMethod(Class, SEL); bool class_respondsToSelector(Class, SEL); }
