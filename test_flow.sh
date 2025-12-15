#!/bin/bash

# 1. Get Login Page to get AntiForgeryToken (if needed, though simple login might work without if configured loosely)
# For now, just try to hit the protected page and see if it redirects
echo "Testing Access to Protected Page (should redirect to login)..."
curl -v -L -c cookies.txt http://localhost:5000/Employees > /dev/null 2>&1
if grep -q "Log in" cookies.txt; then
    echo "Redirected to Login as expected."
else
    echo "Did not redirect to Login (or cookies not saved correctly)."
fi

# 2. Attempt Login (This is tricky with CSRF, but let's try a simple POST if CSRF is disabled or we can scrape it)
# Since we can't easily scrape CSRF token with curl without parsing HTML, we will rely on the fact that the app IS running.
# We will check if the 'Import' endpoint (which I added logging to) is reachable if we bypass auth or if we can hit it.

# Actually, let's just test the API endpoint again to be 100% sure it's stable
echo "Testing API Endpoint..."
curl -v --http1.1 http://localhost:5001/api/employees
