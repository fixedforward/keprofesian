# Never commit member data

- The xlsx and the Postgres data (the local `pgdata` volume, the Neon database) hold real names, phone numbers and addresses.
- `.gitignore` blocks `*.xlsx` and `*.db`. Tests use fake people only.
