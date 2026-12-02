// Copyright (c) Ubisoft. All Rights Reserved.
// Licensed under the Apache 2.0 License. See LICENSE.md in the project root for license information.

#include "ModuleTotal.h"

import Sample.Seed;
import Sample.Offset;
import Sample.Adjustment;

int module_total()
{
    return seed() + offset() + adjustment();
}
