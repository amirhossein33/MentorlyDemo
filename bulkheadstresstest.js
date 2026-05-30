import http from 'k6/http';
import { check } from 'k6';

export const options = {
    vus: 50, // 10 concurrent users
    duration: '1m', // Test duration of 1 minutes
};

export default function () {
    const url = 'https://localhost:7208/ProfileSummary/net-2024';

    const params = {
        headers: {
            'Content-Type': 'application/json',
        },
        insecureSkipTLSVerify: true,
    };

    const res = http.get(url, params);

    // Check if the response is successful (200, 429, 503, etc.)
    check(res, {
        'is status 200': (r) => r.status === 200,
        'is status 429 (Rate Limited)': (r) => r.status === 429,
        'is status 503 (Service Unavailable)': (r) => r.status === 503,
        'is not 500': (r) => r.status !== 500,
    });
}
