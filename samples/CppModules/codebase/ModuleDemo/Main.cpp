// Copyright (c) Ubisoft. All Rights Reserved.
// Licensed under the Apache 2.0 License. See LICENSE.md in the project root for license information.

#include "ModuleTotal.h"

#include <cstdio>

int main()
{
    const int total = module_total();
    std::printf("Module total = %d\n", total);
    return total == 42 ? 0 : 1;
}
