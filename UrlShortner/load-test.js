import http from 'k6/http';

export const options = {
    vus: 50,
    iterations: 100000,
};

export default function () {
    const response = http.get(
        'http://host.docker.internal:8080/PgvXZJ',
        {
            redirects: 0,
        }
    );

    if (response.status !== 302) {
        console.log(
            `Status: ${response.status} Body: ${response.body}`
        );
    }
}