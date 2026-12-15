# Upload the master list

- Go to http://localhost:5077/admin, log in, choose the xlsx and click **Upload**.
- The first sheet needs a header row with a `No.Contact` column. Title rows above it are fine.
- Rows are matched by phone number:
  - a new phone is added
  - a known phone is updated
  - an active member missing from the file becomes inactive (they can't sign up any more, and an existing profile stays)
- Bad rows (bad phone, no name, duplicate phone) are skipped and listed with their Excel row number.
- A file with no valid rows is rejected, so a wrong sheet can't deactivate everyone.
