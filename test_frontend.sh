#!/bin/bash

BASE_URL="http://localhost:5000"
API_URL="http://localhost:5001/api"
COOKIE_FILE="cookies.txt"

# 1. Login (Simulated by getting the login page, actual login is hard with CSRF via curl)
# We will rely on the API to get data and then try to access the frontend pages.
# If we are redirected to login, that verifies the auth protection.

echo "=== 1. Testing API to get an Employee ID ==="
EMPLOYEE_JSON=$(curl -s --http1.1 $API_URL/employees)
# Extract first ID using grep/sed (simple parsing)
EMPLOYEE_ID=$(echo $EMPLOYEE_JSON | grep -o '"id":[0-9]*' | head -1 | cut -d':' -f2)

if [ -z "$EMPLOYEE_ID" ]; then
    echo "No employees found via API. Cannot test Edit/Delete/Download."
    echo "Please create an employee manually or via API first."
    # Try to create one via API
    echo "Attempting to create test employee via API..."
    curl -X POST --http1.1 $API_URL/employees/register \
         -H "Content-Type: application/json" \
         -d '{
               "firstName": "Test",
               "lastName": "User",
               "documentNumber": "99999999",
               "email": "test@example.com",
               "birthDate": "1990-01-01T00:00:00Z",
               "phoneNumber": "1234567890",
               "hireDate": "2023-01-01T00:00:00Z",
               "departmentId": 1,
               "jobTitleId": 1,
               "educationLevelId": 1,
               "status": 1,
               "salary": 50000,
               "professionalProfile": "Test Profile"
             }'
    # Fetch ID again
    EMPLOYEE_JSON=$(curl -s --http1.1 $API_URL/employees)
    EMPLOYEE_ID=$(echo $EMPLOYEE_JSON | grep -o '"id":[0-9]*' | head -1 | cut -d':' -f2)
fi

echo "Using Employee ID: $EMPLOYEE_ID"

echo "=== 2. Testing Frontend Pages (Expect Redirect to Login) ==="
# We expect 302 Found (Redirect) because we are not logged in
HTTP_CODE=$(curl -o /dev/null -s -w "%{http_code}\n" $BASE_URL/Employees/Create)
if [ "$HTTP_CODE" == "302" ]; then
    echo "✓ /Employees/Create redirects to login (Protected)"
else
    echo "✗ /Employees/Create returned $HTTP_CODE (Expected 302)"
fi

if [ ! -z "$EMPLOYEE_ID" ]; then
    HTTP_CODE=$(curl -o /dev/null -s -w "%{http_code}\n" $BASE_URL/Employees/Edit/$EMPLOYEE_ID)
    if [ "$HTTP_CODE" == "302" ]; then
        echo "✓ /Employees/Edit/$EMPLOYEE_ID redirects to login (Protected)"
    else
        echo "✗ /Employees/Edit/$EMPLOYEE_ID returned $HTTP_CODE (Expected 302)"
    fi

    HTTP_CODE=$(curl -o /dev/null -s -w "%{http_code}\n" $BASE_URL/Employees/Delete/$EMPLOYEE_ID)
    if [ "$HTTP_CODE" == "302" ]; then
        echo "✓ /Employees/Delete/$EMPLOYEE_ID redirects to login (Protected)"
    else
        echo "✗ /Employees/Delete/$EMPLOYEE_ID returned $HTTP_CODE (Expected 302)"
    fi
    
    HTTP_CODE=$(curl -o /dev/null -s -w "%{http_code}\n" $BASE_URL/Employees/DownloadResume/$EMPLOYEE_ID)
    if [ "$HTTP_CODE" == "302" ]; then
        echo "✓ /Employees/DownloadResume/$EMPLOYEE_ID redirects to login (Protected)"
    else
        echo "✗ /Employees/DownloadResume/$EMPLOYEE_ID returned $HTTP_CODE (Expected 302)"
    fi
fi

echo "=== 3. Testing Import Endpoint (POST) ==="
# This requires a file and auth, so we expect 302 or 400 if we try without auth/file
HTTP_CODE=$(curl -X POST -o /dev/null -s -w "%{http_code}\n" $BASE_URL/Employees/Import)
if [ "$HTTP_CODE" == "302" ]; then
    echo "✓ /Employees/Import redirects to login (Protected)"
else
    echo "✗ /Employees/Import returned $HTTP_CODE (Expected 302)"
fi

echo "=== Test Complete ==="
