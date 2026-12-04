Olive Branch Bakes - Phase 3 Test Table

Pricing Rule P4: Volume Tiers

taxe Rate: 8.50%

Test P4-01: Just below the first threshold

Subtotal: $49.99
Discount: $0.00
Discount subtotal: $49.99
Tax: $49.99 * 0.085 = $4.24915
Expected Total: $49.99 + $4.24915 = $54.23915
Expected Displayed Total: $54.24
Expected Result: No discount applied, tax calculated correctly, total rounded to nearest cent.

Test P4-02: Just exact at the first threshold

Subtotal: $50.00
Discount: $50.00 * 0.05 = $2.50
Discounted subtotal: $50.00 - $2.50 = $47.50
Tax: $47.50 * 0.085 = $4.0375
Expected Total: $47.50 + $4.0375 = $51.5375
Expected Displayed Total: $51.54
Expected Result: 5% Discount applied, tax calculated correctly, total rounded to nearest cent.

Test P4-03: Just above the first threshold

Subtotal: $50.01
Discount: $50.01 * 0.05 = $2.5005
Discounted subtotal: $50.01 - $2.5005 = $47.5095
Tax: $47.5095 * 0.085 = $4.0383075
Expected Total: $47.5095 + $4.0383075 = $51.5478075
Expected Displayed Total: $51.55
Expected Result: 5% Discount applied, tax calculated correctly, total rounded to nearest cent.

Test P4-04: Just below the second threshold

subtotal: $99.99
Discount: $99.99 * 0.05 = $4.9995
Discounted subtotal: $99.99 - $4.9995 = $94.9905
Tax: $94.9905 * 0.085 = $8.0741925
Expected Total: $94.9905 + $8.0741925 = $103.0646925
Expected Displayed Total: $103.06
Expected Result: 5% Discount applied, tax calculated correctly, total rounded to nearest cent.

Test P4-05: Just exact at the second threshold

Subtotal: $100.00
Discount: $100.00 * 0.12 = $12.00
Discounted subtotal: $100.00 - $12.00 = $88.00
Tax: $88.00 * 0.085 = $7.48
Expected Total: $88.00 + $7.48 = $95.48
Expected Displayed Total: $95.48
Expected Result: 12% Discount applied, tax calculated correctly, total rounded to nearest cent.

Test P4-06: Just above the second threshold

Subtotal: $100.01
Discount: $100.01 * 0.12 = $12.0012
Discounted subtotal: $100.01 - $12.0012 = $88.0088
Tax: $88.0088 * 0.085 = $7.480748
Expected Total: $88.0088 + $7.480748 = $95.489548
Expected Displayed Total: $95.49
Expected Result: 12% Discount applied, tax calculated correctly, total rounded to nearest cent.

Rule 03: Pickup Slots

Test 03-01: Selecting a pickup slot on a closed day.
Input: Customer selects a pickup slot for their order. It's Monday.
Expected Result: The system should not allow the customer to select a pickup slot, as the bakery is closed on Mondays.

Test 03-02: Selecting a pickup slot on a Sunday.
Input: Customer selects a pickup slot for their order. It's Sunday at 10:00am.
Expected Result: The system should accept the customer to select a pickup slot if has fewer than four orders, as the bakery is open on Sundays from 7:00am to 1:00pm.

Test 03-03: Selecting a pickup slot on a full Pickup slot.
Input: Customer selects a pickup slot for their order. It's Saturday at 2:00pm.
Expected Result: The system should not allow the customer to select a pickup slot, as all available slots are full.

Test 03-04: Selecting a pickup slot on another day.
Input: Customer selects a pickup slot for their order. It's Wednesday at 3:30pm.
Expected Result: The system should accept the customer to select a pickup slot if has fewer than four orders, as the bakery is open on Wednesdays from 7:00am to 5:30pm.

Actual Test Results: 
Actual results will be recorded after running the tests. Each test will be marked as "Pass" or "Fail" based on whether the expected results match the actual results. 
Any discrepancies will be documented for further investigation and resolution.

Seasonal Availability Test: Apple Cider Donut
Quantity: 1
Calculation: 1 * $1.75 = $1.75
Expected Result: $1.75

Quantity: 6 
Calculation: 6 * $1.75 = $10.50
Expected Result: $10.50

Quantity: 12
Calculation: 12 * $1.75 = $21.00
Expected Result: $21.00