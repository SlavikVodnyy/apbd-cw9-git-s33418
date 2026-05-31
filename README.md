Passwords must not be stored as plain text because a database leak would immediately expose every user’s real password. Since people often reuse passwords, one leak can compromise email, banking, school, or work accounts too. A server should store only a password hash produced by a password-hashing algorithm.

Raw SHA-256 is not good for passwords because it is too fast. Attackers can try huge numbers of guesses per second using GPUs. Password hashing needs to be intentionally slow and salted, using tools like PasswordHasher, BCrypt, Argon2, or PBKDF2.

Salt is random data added to each password before hashing. It makes identical passwords produce different hashes and prevents attackers from using one precomputed table, like a rainbow table, against every user.

Salt and pepper are different:

Salt: unique per password/user, stored with the hash, not secret.
Pepper: shared secret value, stored outside the database, for example in environment variables or user secrets.
Authentication answers: “Who are you?”
Example: logging in with email and password.

Authorization answers: “What are you allowed to do?”
Example: only users with the Admin role can open /Admin.

Hiding a link in a view is not security because users can still type the URL manually, use browser dev tools, or send a direct HTTP request. Security must be enforced on the server, for example with [Authorize] or [Authorize(Roles = "Admin")].

A “there is no such user” login message is a problem because it reveals which emails are registered. Attackers can use that for account enumeration, phishing, or targeted password attacks. A safer message is generic, like “Invalid login attempt.”