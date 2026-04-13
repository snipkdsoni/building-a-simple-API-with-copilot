# Activity 2: Debugging API Code with Copilot

## Bugs Identified and Fixed
- **Missing Validation**: Copilot suggested adding `[Required]` and `[EmailAddress]` attributes to the `User` model to prevent bad data.
- **Handling Non-Existent Users**: Copilot updated the GET and DELETE endpoints to return a `404 NotFound` response when the requested user ID isn't found in the database.
- **Unhandled Exceptions**: Copilot assisted in catching exceptions and setting up a clear standard via the `ControllerBase` methods, which directly paved the way for the global exception handling in Part 3.
