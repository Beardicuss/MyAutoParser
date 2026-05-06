# Security Policy

## Supported Versions

We provide security patches for the following versions of MyAutoParser:

| Version | Supported |
| ------- | --------- |
| 1.0.x   | ✅        |
| < 1.0.0 | ❌        |

## Reporting a Vulnerability

If you discover a potential security vulnerability in this project, please **do not** open a public issue. Instead, please report it privately.

### Contact Method
Please send all security-related reports to **beardicuss.dev@gmail.com**.

### What to Include
When reporting a vulnerability, please include:
- A detailed description of the vulnerability.
- Clear reproduction steps (including code or tool versions).
- An assessment of the potential impact.
- Any proof-of-concept (PoC) code or screenshots if available.

## Response Timeline

We take security seriously and will respond as quickly as possible:
- **Acknowledgement:** Within 48 hours.
- **Initial Assessment:** Within 7 days.
- **Patch or Mitigation:** Within 90 days of confirmation.
- **Public Disclosure:** Coordinated after a patch is released and users have had time to update.

## Security Advisories

Security advisories will be published via [GitHub Security Advisories](https://github.com/Beardicuss/MyAutoParser/security/advisories).

## Out of Scope

The following are generally considered out of scope:
- Social engineering attacks against maintainers.
- Denial of Service (DoS) attacks on any public-facing infrastructure.
- Vulnerabilities in 3rd party services or dependencies (unless they are misconfigured by this project).

## Bug Bounty

We do not currently offer a monetary bug bounty program, but we deeply appreciate the efforts of security researchers and will provide public attribution if desired.

## Security Best Practices for Contributors

- **No Secrets:** Never commit API keys, passwords, or credentials to the repository.
- **Pin Dependencies:** Use specific versions for external libraries.
- **Sanitize Inputs:** Always validate and sanitize any external data processed by the parser.
