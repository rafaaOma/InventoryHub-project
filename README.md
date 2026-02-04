# Reflection – InventoryHub

## Overview
This project focused on integrating a Blazor WebAssembly front-end with an ASP.NET Core Minimal API.  
Microsoft Copilot was used to assist with integration, debugging, JSON structuring, and basic performance review.

---

## Copilot Assistance

### Integration and Debugging
Copilot helped generate the initial API integration using `HttpClient` and assisted in handling common issues such as:
- Incorrect API routes
- CORS configuration problems
- JSON deserialization errors

This made the debugging process faster and more structured.

---

### JSON Structure
Copilot assisted in refining the API response to return standardized JSON that includes required product fields and a nested category object.  
The final structure was validated using an HTTP request file.

---

## Performance and Code Quality
- The front-end logic was reviewed to ensure API calls occur only once during component initialization.
- Back-end caching was implemented using `IMemoryCache` to reduce server load.
- Code was refactored to improve readability and avoid unnecessary repetition.

---

## Key Takeaways
This activity demonstrated how Copilot can be effectively used to:
- Speed up full-stack integration
- Identify and resolve common development issues
- Improve code clarity and maintainability without overengineering

---

## Conclusion
Microsoft Copilot proved to be a helpful development assistant by improving productivity and supporting best practices throughout the InventoryHub project.
