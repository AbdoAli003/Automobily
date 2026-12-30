using System;
using System.Collections.Generic;
using System.Text;

namespace Automobily.Contracts.Authentication;

public record CustomerMeResponse(string CustomerId, string CustomerName);
