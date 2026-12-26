#pragma once
#define RTLD_DEFAULT ((void*)-2)
extern "C" void* dlsym(void*, const char*);
