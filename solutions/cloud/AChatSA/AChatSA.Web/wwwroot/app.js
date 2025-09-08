import DOMPurify from './lib/dompurify/dist/purify.es.mjs';
import * as marked from './lib/marked/dist/marked.esm.js';

const purify = DOMPurify(window);

customElements.define('assistant-message', class extends HTMLElement {
    static observedAttributes = ['markdown'];

    attributeChangedCallback(name, oldValue, newValue) {
        if (name === 'markdown') {
            // Remove citation tags but keep their content
            newValue = newValue.replace(/<citation[^>]*>/g, '');
            newValue = newValue.replace(/<\/citation>/g, '');
            
            console.log('Processing markdown content:', newValue);
            
            // Add extra debugging to see what marked is generating before our renderer
            const originalRenderer = marked.Renderer.prototype.link;
            console.log('Original marked renderer:', originalRenderer);
            
            // Configure marked with custom renderer for links
            // New marked.js API uses different signature: link({ href, title, tokens })
            marked.use({
                renderer: {
                    link(token) {
                        // Modern marked.js passes a single token object with href, title, and tokens properties
                        console.log('Link renderer received token:', token);
                        
                        let safeHref = '';
                        let safeTitle = '';
                        let safeText = '';
                        
                        // Extract href from the token object
                        if (token && typeof token === 'object') {
                            // New API: token.href contains the URL
                            safeHref = token.href || '';
                            safeTitle = token.title || '';
                            
                            // New API: token.tokens contains the link text that needs parsing
                            if (token.tokens && Array.isArray(token.tokens)) {
                                // Parse the tokens to get the actual text
                                safeText = token.tokens.map(t => t.text || t.raw || '').join('');
                            }
                        } else {
                            // Fallback for older API signature (href, title, text)
                            safeHref = String(arguments[0] || '');
                            safeTitle = String(arguments[1] || '');
                            safeText = String(arguments[2] || '');
                        }
                        
                        console.log('Link renderer final values:', { href: safeHref, title: safeTitle, text: safeText });
                        
                        return `<a href="${safeHref}"${safeTitle ? ` title="${safeTitle}"` : ''} target="_blank" rel="noopener noreferrer">${safeText}</a>`;
                    }
                }
            });
            
            const elements = marked.parse(newValue);
            this.innerHTML = purify.sanitize(elements, { 
                KEEP_CONTENT: false,
                ADD_ATTR: ['target', 'rel'],
                ALLOW_ATTR_PREFIX: ['data-'],
                ADD_TAGS: ['a'],
                ALLOWED_ATTR: ['href', 'title', 'target', 'rel']
            });

            // Within text nodes, unescape the &lt; entities otherwise it will be displayed
            // to the user as escaped if the element uses preformatted styling. This is safe
            // because we're only updating the text content of text nodes.
            const walker = document.createTreeWalker(this, NodeFilter.SHOW_TEXT);
            while (walker.nextNode()) {
                walker.currentNode.textContent = walker.currentNode.textContent.replace(/&lt;/g, '<');
            }
        }
    }
});

// SIG // Begin signature block
// SIG // MIIoQQYJKoZIhvcNAQcCoIIoMjCCKC4CAQExDzANBglg
// SIG // hkgBZQMEAgEFADB3BgorBgEEAYI3AgEEoGkwZzAyBgor
// SIG // BgEEAYI3AgEeMCQCAQEEEBDgyQbOONQRoqMAEEvTUJAC
// SIG // AQACAQACAQACAQACAQAwMTANBglghkgBZQMEAgEFAAQg
// SIG // 1gFA94JJr9K//720x5A91bn8+qZ1js99vCQ9wHBwX4Sg
// SIG // gg12MIIF9DCCA9ygAwIBAgITMwAABARsdAb/VysncgAA
// SIG // AAAEBDANBgkqhkiG9w0BAQsFADB+MQswCQYDVQQGEwJV
// SIG // UzETMBEGA1UECBMKV2FzaGluZ3RvbjEQMA4GA1UEBxMH
// SIG // UmVkbW9uZDEeMBwGA1UEChMVTWljcm9zb2Z0IENvcnBv
// SIG // cmF0aW9uMSgwJgYDVQQDEx9NaWNyb3NvZnQgQ29kZSBT
// SIG // aWduaW5nIFBDQSAyMDExMB4XDTI0MDkxMjIwMTExNFoX
// SIG // DTI1MDkxMTIwMTExNFowdDELMAkGA1UEBhMCVVMxEzAR
// SIG // BgNVBAgTCldhc2hpbmd0b24xEDAOBgNVBAcTB1JlZG1v
// SIG // bmQxHjAcBgNVBAoTFU1pY3Jvc29mdCBDb3Jwb3JhdGlv
// SIG // bjEeMBwGA1UEAxMVTWljcm9zb2Z0IENvcnBvcmF0aW9u
// SIG // MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA
// SIG // tCg32mOdDA6rBBnZSMwxwXegqiDEUFlvQH9Sxww07hY3
// SIG // w7L52tJxLg0mCZjcszQddI6W4NJYb5E9QM319kyyE0l8
// SIG // EvA/pgcxgljDP8E6XIlgVf6W40ms286Cr0azaA1f7vaJ
// SIG // jjNhGsMqOSSSXTZDNnfKs5ENG0bkXeB2q5hrp0qLsm/T
// SIG // WO3oFjeROZVHN2tgETswHR3WKTm6QjnXgGNj+V6rSZJO
// SIG // /WkTqc8NesAo3Up/KjMwgc0e67x9llZLxRyyMWUBE9co
// SIG // T2+pUZqYAUDZ84nR1djnMY3PMDYiA84Gw5JpceeED38O
// SIG // 0cEIvKdX8uG8oQa047+evMfDRr94MG9EWwIDAQABo4IB
// SIG // czCCAW8wHwYDVR0lBBgwFgYKKwYBBAGCN0wIAQYIKwYB
// SIG // BQUHAwMwHQYDVR0OBBYEFPIboTWxEw1PmVpZS+AzTDwo
// SIG // oxFOMEUGA1UdEQQ+MDykOjA4MR4wHAYDVQQLExVNaWNy
// SIG // b3NvZnQgQ29ycG9yYXRpb24xFjAUBgNVBAUTDTIzMDAx
// SIG // Mis1MDI5MjMwHwYDVR0jBBgwFoAUSG5k5VAF04KqFzc3
// SIG // IrVtqMp1ApUwVAYDVR0fBE0wSzBJoEegRYZDaHR0cDov
// SIG // L3d3dy5taWNyb3NvZnQuY29tL3BraW9wcy9jcmwvTWlj
// SIG // Q29kU2lnUENBMjAxMV8yMDExLTA3LTA4LmNybDBhBggr
// SIG // BgEFBQcBAQRVMFMwUQYIKwYBBQUHMAKGRWh0dHA6Ly93
// SIG // d3cubWljcm9zb2Z0LmNvbS9wa2lvcHMvY2VydHMvTWlj
// SIG // Q29kU2lnUENBMjAxMV8yMDExLTA3LTA4LmNydDAMBgNV
// SIG // HRMBAf8EAjAAMA0GCSqGSIb3DQEBCwUAA4ICAQCI5g/S
// SIG // KUFb3wdUHob6Qhnu0Hk0JCkO4925gzI8EqhS+K4umnvS
// SIG // BU3acsJ+bJprUiMimA59/5x7WhJ9F9TQYy+aD9AYwMtb
// SIG // KsQ/rst+QflfML+Rq8YTAyT/JdkIy7R/1IJUkyIS6srf
// SIG // G1AKlX8n6YeAjjEb8MI07wobQp1F1wArgl2B1mpTqHND
// SIG // lNqBjfpjySCScWjUHNbIwbDGxiFr93JoEh5AhJqzL+8m
// SIG // onaXj7elfsjzIpPnl8NyH2eXjTojYC9a2c4EiX0571Ko
// SIG // mhENF3RtR25A7/X7+gk6upuE8tyMy4sBkl2MUSF08U+E
// SIG // 2LOVcR8trhYxV1lUi9CdgEU2CxODspdcFwxdT1+G8YNc
// SIG // gzHyjx3BNSI4nOZcdSnStUpGhCXbaOIXfvtOSfQX/UwJ
// SIG // oruhCugvTnub0Wna6CQiturglCOMyIy/6hu5rMFvqk9A
// SIG // ltIJ0fSR5FwljW6PHHDJNbCWrZkaEgIn24M2mG1M/Ppb
// SIG // /iF8uRhbgJi5zWxo2nAdyDBqWvpWxYIoee/3yIWpquVY
// SIG // cYGhJp/1I1sq/nD4gBVrk1SKX7Do2xAMMO+cFETTNSJq
// SIG // fTSSsntTtuBLKRB5mw5qglHKuzapDiiBuD1Zt4QwxA/1
// SIG // kKcyQ5L7uBayG78kxlVNNbyrIOFH3HYmdH0Pv1dIX/Mq
// SIG // 7avQpAfIiLpOWwcbjzCCB3owggVioAMCAQICCmEOkNIA
// SIG // AAAAAAMwDQYJKoZIhvcNAQELBQAwgYgxCzAJBgNVBAYT
// SIG // AlVTMRMwEQYDVQQIEwpXYXNoaW5ndG9uMRAwDgYDVQQH
// SIG // EwdSZWRtb25kMR4wHAYDVQQKExVNaWNyb3NvZnQgQ29y
// SIG // cG9yYXRpb24xMjAwBgNVBAMTKU1pY3Jvc29mdCBSb290
// SIG // IENlcnRpZmljYXRlIEF1dGhvcml0eSAyMDExMB4XDTEx
// SIG // MDcwODIwNTkwOVoXDTI2MDcwODIxMDkwOVowfjELMAkG
// SIG // A1UEBhMCVVMxEzARBgNVBAgTCldhc2hpbmd0b24xEDAO
// SIG // BgNVBAcTB1JlZG1vbmQxHjAcBgNVBAoTFU1pY3Jvc29m
// SIG // dCBDb3Jwb3JhdGlvbjEoMCYGA1UEAxMfTWljcm9zb2Z0
// SIG // IENvZGUgU2lnbmluZyBQQ0EgMjAxMTCCAiIwDQYJKoZI
// SIG // hvcNAQEBBQADggIPADCCAgoCggIBAKvw+nIQHC6t2G6q
// SIG // ghBNNLrytlghn0IbKmvpWlCquAY4GgRJun/DDB7dN2vG
// SIG // EtgL8DjCmQawyDnVARQxQtOJDXlkh36UYCRsr55JnOlo
// SIG // XtLfm1OyCizDr9mpK656Ca/XllnKYBoF6WZ26DJSJhIv
// SIG // 56sIUM+zRLdd2MQuA3WraPPLbfM6XKEW9Ea64DhkrG5k
// SIG // NXimoGMPLdNAk/jj3gcN1Vx5pUkp5w2+oBN3vpQ97/vj
// SIG // K1oQH01WKKJ6cuASOrdJXtjt7UORg9l7snuGG9k+sYxd
// SIG // 6IlPhBryoS9Z5JA7La4zWMW3Pv4y07MDPbGyr5I4ftKd
// SIG // gCz1TlaRITUlwzluZH9TupwPrRkjhMv0ugOGjfdf8NBS
// SIG // v4yUh7zAIXQlXxgotswnKDglmDlKNs98sZKuHCOnqWbs
// SIG // YR9q4ShJnV+I4iVd0yFLPlLEtVc/JAPw0XpbL9Uj43Bd
// SIG // D1FGd7P4AOG8rAKCX9vAFbO9G9RVS+c5oQ/pI0m8GLhE
// SIG // fEXkwcNyeuBy5yTfv0aZxe/CHFfbg43sTUkwp6uO3+xb
// SIG // n6/83bBm4sGXgXvt1u1L50kppxMopqd9Z4DmimJ4X7Iv
// SIG // hNdXnFy/dygo8e1twyiPLI9AN0/B4YVEicQJTMXUpUMv
// SIG // dJX3bvh4IFgsE11glZo+TzOE2rCIF96eTvSWsLxGoGyY
// SIG // 0uDWiIwLAgMBAAGjggHtMIIB6TAQBgkrBgEEAYI3FQEE
// SIG // AwIBADAdBgNVHQ4EFgQUSG5k5VAF04KqFzc3IrVtqMp1
// SIG // ApUwGQYJKwYBBAGCNxQCBAweCgBTAHUAYgBDAEEwCwYD
// SIG // VR0PBAQDAgGGMA8GA1UdEwEB/wQFMAMBAf8wHwYDVR0j
// SIG // BBgwFoAUci06AjGQQ7kUBU7h6qfHMdEjiTQwWgYDVR0f
// SIG // BFMwUTBPoE2gS4ZJaHR0cDovL2NybC5taWNyb3NvZnQu
// SIG // Y29tL3BraS9jcmwvcHJvZHVjdHMvTWljUm9vQ2VyQXV0
// SIG // MjAxMV8yMDExXzAzXzIyLmNybDBeBggrBgEFBQcBAQRS
// SIG // MFAwTgYIKwYBBQUHMAKGQmh0dHA6Ly93d3cubWljcm9z
// SIG // b2Z0LmNvbS9wa2kvY2VydHMvTWljUm9vQ2VyQXV0MjAx
// SIG // MV8yMDExXzAzXzIyLmNydDCBnwYDVR0gBIGXMIGUMIGR
// SIG // BgkrBgEEAYI3LgMwgYMwPwYIKwYBBQUHAgEWM2h0dHA6
// SIG // Ly93d3cubWljcm9zb2Z0LmNvbS9wa2lvcHMvZG9jcy9w
// SIG // cmltYXJ5Y3BzLmh0bTBABggrBgEFBQcCAjA0HjIgHQBM
// SIG // AGUAZwBhAGwAXwBwAG8AbABpAGMAeQBfAHMAdABhAHQA
// SIG // ZQBtAGUAbgB0AC4gHTANBgkqhkiG9w0BAQsFAAOCAgEA
// SIG // Z/KGpZjgVHkaLtPYdGcimwuWEeFjkplCln3SeQyQwWVf
// SIG // Liw++MNy0W2D/r4/6ArKO79HqaPzadtjvyI1pZddZYSQ
// SIG // fYtGUFXYDJJ80hpLHPM8QotS0LD9a+M+By4pm+Y9G6XU
// SIG // tR13lDni6WTJRD14eiPzE32mkHSDjfTLJgJGKsKKELuk
// SIG // qQUMm+1o+mgulaAqPyprWEljHwlpblqYluSD9MCP80Yr
// SIG // 3vw70L01724lruWvJ+3Q3fMOr5kol5hNDj0L8giJ1h/D
// SIG // Mhji8MUtzluetEk5CsYKwsatruWy2dsViFFFWDgycSca
// SIG // f7H0J/jeLDogaZiyWYlobm+nt3TDQAUGpgEqKD6CPxNN
// SIG // ZgvAs0314Y9/HG8VfUWnduVAKmWjw11SYobDHWM2l4bf
// SIG // 2vP48hahmifhzaWX0O5dY0HjWwechz4GdwbRBrF1HxS+
// SIG // YWG18NzGGwS+30HHDiju3mUv7Jf2oVyW2ADWoUa9WfOX
// SIG // pQlLSBCZgB/QACnFsZulP0V3HjXG0qKin3p6IvpIlR+r
// SIG // +0cjgPWe+L9rt0uX4ut1eBrs6jeZeRhL/9azI2h15q/6
// SIG // /IvrC4DqaTuv/DDtBEyO3991bWORPdGdVk5Pv4BXIqF4
// SIG // ETIheu9BCrE/+6jMpF3BoYibV3FWTkhFwELJm3ZbCoBI
// SIG // a/15n8G9bW1qyVJzEw16UM0xghojMIIaHwIBATCBlTB+
// SIG // MQswCQYDVQQGEwJVUzETMBEGA1UECBMKV2FzaGluZ3Rv
// SIG // bjEQMA4GA1UEBxMHUmVkbW9uZDEeMBwGA1UEChMVTWlj
// SIG // cm9zb2Z0IENvcnBvcmF0aW9uMSgwJgYDVQQDEx9NaWNy
// SIG // b3NvZnQgQ29kZSBTaWduaW5nIFBDQSAyMDExAhMzAAAE
// SIG // BGx0Bv9XKydyAAAAAAQEMA0GCWCGSAFlAwQCAQUAoIGu
// SIG // MBkGCSqGSIb3DQEJAzEMBgorBgEEAYI3AgEEMBwGCisG
// SIG // AQQBgjcCAQsxDjAMBgorBgEEAYI3AgEVMC8GCSqGSIb3
// SIG // DQEJBDEiBCC6Y/kY/g3bA+Lg/pLpLpYpLpLpLpLpLpLp
// SIG // LgYjBCBgorBgEEAYI3AgEMMTQwMqAUgBIATQBpAGMAcg
// SIG // BvAHMAbwBmAHShGoAYaHR0cDovL3d3dy5taWNyb3NvZnQu
// SIG // Y29tMA0GCSqGSIb3DQEBAQUABIIBAJ0zCfqkr+r+M6nK
// SIG // 5OSfaKXBTDPaKahV0+rW0KsrIgP4CJ2s6A5BxVlNqRd6
// SIG // nP1NGsBScwoDHTfc88UrQ4+sxOAuHNzXvxPB+lUz3DT9
// SIG // 94pP7OlhT7KX6KbrAI+fizDfDY+bBBiLOkS4UoId+d53
// SIG // X9SOqD+LMwxp06QddZGpGdenyLVzD6rmQQXk2T9kE+a0
// SIG // CFSsLmnyd8BPD+4OidtBB0FIwP2R931Cle5sDIiEwh7K
// SIG // w833bpXgGwTjDbT345nIb6YKCPdcx/mlO87QrrdLY4iy
// SIG // zlnQnpDOA6RdmZW6grHr9nAiYhX2vkM40YtvcKdDT3BF
// SIG // UvSITR3Rkq+pkxcl+JahghetMIIXqQYKKwYBBAGCNwMD
// SIG // ATGCF5kwgheVBgkqhkiG9w0BBwKggheGMIIXggIBAzEP
// SIG // MA0GCWCGSAFlAwQCAQUAMIIBWgYLKoZIhvcNAQkQAQSg
// SIG // ggFJBIIBRTCCAUECAQEGCisGAQQBhFkKAwEwMTANBglg
// SIG // hkgBZQMEAgEFAAQg3xSHDX/OJ7eMQEIG8c/ztxtUK95n
// SIG // boZWFm81Il2wY/0CBmguAKZivBgTMjAyNTA3MTcwMDM0
// SIG // NDAuMzYyWjAEgAIB9KCB2aSB1jCB0zELMAkGA1UEBhMC
// SIG // VVMxEzARBgNVBAgTCldhc2hpbmd0b24xEDAOBgNVBAcT
// SIG // B1JlZG1vbmQxHjAcBgNVBAoTFU1pY3Jvc29mdCBDb3Jw
// SIG // b3JhdGlvbjEtMCsGA1UECxMkTWljcm9zb2Z0IElyZWxh
// SIG // bmQgT3BlcmF0aW9ucyBMaW1pdGVkMScwJQYDVQQLEx5u
// SIG // U2hpZWxkIFRTUyBFU046NDAxQS0wNUUwLUQ5NDcxJTAj
// SIG // BgNVBAMTHE1pY3Jvc29mdCBUaW1lLVN0YW1wIFNlcnZp
// SIG // Y2WgghH7MIIHKDCCBRCgAwIBAgITMwAAAf7QqMJ7NCEL
// SIG // AQABAAAB/jANBgkqhkiG9w0BAQsFADB8MQswCQYDVQQG
// SIG // EwJVUzETMBEGA1UECBMKV2FzaGluZ3RvbjEQMA4GA1UE
// SIG // BxMHUmVkbW9uZDEeMBwGA1UEChMVTWljcm9zb2Z0IENv
// SIG // cnBvcmF0aW9uMSYwJAYDVQQDEx1NaWNyb3NvZnQgVGlt
// SIG // ZS1TdGFtcCBQQ0EgMjAxMDAeFw0yNDA3MjUxODMxMTha
// SIG // Fw0yNTEwMjIxODMxMThaMIHTMQswCQYDVQQGEwJVUzET
// SIG // MBEGA1UECBMKV2FzaGluZ3RvbjEQMA4GA1UEBxMHUmVk
// SIG // bW9uZDEeMBwGA1UEChMVTWljcm9zb2Z0IENvcnBvcmF0
// SIG // aW9uMS0wKwYDVQQLEyRNaWNyb3NvZnQgSXJlbGFuZCBP
// SIG // cGVyYXRpb25zIExpbWl0ZWQxJzAlBgNVBAsTHm5TaGll
// SIG // bGQgVFNTIEVTTjo0MDFBLTA1RTAtRDk0NzElMCMGA1UE
// SIG // AxMcTWljcm9zb2Z0IFRpbWUtU3RhbXAgU2VydmljZTCC
// SIG // AiIwDQYJKoZIhvcNAQEBBQADggIPADCCAgoCggIBALy8
// SIG // IRcVpagON6JbBODwnoGeJkn7B9mE0ihGL/Bp99+tgZms
// SIG // nHX+U97UMaT9zVputmB1IniEF8PtLuKpWsuADdyKJyPu
// SIG // OzaYvX6OdsXQFzF9KRq3NHqlvEVjd2381zyr9OztfIth
// SIG // 4w8i7ssGMigPRZlm3j42oX/TMHfEIMoJD7cA61UBi8jp
// SIG // MjN1U4hyqoRrvQQhlUXR1vZZjzK61JT1omFfS1QgeVWH
// SIG // fgBFLXX6gHapc1cQOdxIMUqoaeiW3xCp03XHz+k/DIq9
// SIG // B68E07VdodsgwbY120CGqsnCjm+t9xn0ZJ9teizgwYN+
// SIG // z/8cIaHV0/NWQtmhze3sRA5pm4lrLIxrxSZJYtoOnbdN
// SIG // XkoTohpoW6J69Kl13AXqjW+kKBfI1/7g1bWPaby+I/Gh
// SIG // FkuPYSlB9Js7ArnCK8FEvsfDLk9Ln+1VwhTRW4glDUU6
// SIG // H8SdweOeHhiYS9H8FE0W4Mgm6S4CjCg4gkbm+uQ4Wng7
// SIG // 1AACU/dykgqHhQqJJT2r24EMmoRmQy/71gFY1+W/Cc4Z
// SIG // cvYBgnSv6ouovnMWdEvMegdsoz22X3QVXx/zQaf9S5+8
// SIG // W3jhEwDp+zk/Q91BrdKvioloGONh5y48oZdWwLuR34K8
// SIG // gDtwwmiHVdrY75CWstqjpxew4I/GutCkE/UIHyX8F569
// SIG // 2Som2DI2lGwjSA58c9spAgMBAAGjggFJMIIBRTAdBgNV
// SIG // HQ4EFgQUb857ifUlNoOZf+f2/uQgYm2xxd0wHwYDVR0j
// SIG // BBgwFoAUn6cVXQBeYl2D9OXSZacbUzUZ6XIwXwYDVR0f
// SIG // BFgwVjBUoFKgUIZOaHR0cDovL3d3dy5taWNyb3NvZnQu
// SIG // Y29tL3BraW9wcy9jcmwvTWljcm9zb2Z0JTIwVGltZS1T
// SIG // dGFtcCUyMFBDQSUyMDIwMTAoMSkuY3JsMGwGCCsGAQUF
// SIG // BwEBBGAwXjBcBggrBgEFBQcwAoZQaHR0cDovL3d3dy5t
// SIG // aWNyb3NvZnQuY29tL3BraW9wcy9jZXJ0cy9NaWNyb3Nv
// SIG // ZnQlMjBUaW1lLVN0YW1wJTIwUENBJTIwMjAxMCgxKS5j
// SIG // cnQwDAYDVR0TAQH/BAIwADAWBgNVHSUBAf8EDDAKBggr
// SIG // BgEFBQcDCDAOBgNVHQ8BAf8EBAMCB4AwDQYJKoZIhvcN
// SIG // AQELBQADggIBAIk+DVLztpcPtHQzLbAbsZl9qN5VUKp0
// SIG // JLiEwBiBgoCPrJe2amTkw3fC6sbB+Blgj087XN7a/AIA
// SIG // b7GCM1oxcIqAowkDg6taATFjcxLCs3JB8QM2KOUs3uzj
// SIG // 5DANwwMVauEkkfMvk0QthnDndCUXmdZT5YZT5fVyPs/D
// SIG // oLTj5kJyy4j/as6Ux8Bc3vrG6kp/HHpHbjGXS8hyZNzY
// SIG // sNwJ4JVP1k8xrEAHXIfUlVeCx4n1J5sE39ItO4irU5TZ
// SIG // Kt28dYsloOze4xmQAUVk9pl/mAFR5Stu7fZ/lrWG5+nD
// SIG // iTV+i7B/MT1QUWACEVZFrDMhAHaD/Xan2mc8Fxpo7lUP
// SIG // d9TYcx44xvhH8NdfA145N1at6lCNa3t+MzDE0c2WRMPN
// SIG // hbqRd74lzUdw1TpUvSR+MeXpnyDWtbrkmnOheAniQg9R
// SIG // mpH0uw+WsjbGmdnvrAVIetilU5YRLEER2UcAksW4sdWO
// SIG // IicPjwzS3NB39fal9l4l9LtkjPQlk047M/UrwoyCksQm
// SIG // RQjb/86SiJbB8e4UDUB0jGyodP8MJ/OroiACxI2s1LMx
// SIG // NPl+q3Dmw31OIfzv9L5mxdwTEfuOawGTABEyEQz8RyQq
// SIG // P+VxoVnYPy6CeV1gazgy+OGDazexUZxxAAK9OrH5amfH
// SIG // nldxbgynT+YdfVlJxlsDtR/2Y1MzqFRold4MIIHcTCCB
// SIG // VmgAwIBAgITMwAAABXF52ueAptJmQAAAAAAFTANBgkq
// SIG // hkiG9w0BAQsFADCBiDELMAkGA1UEBhMCVVMxEzARBgNV
// SIG // BAgTCldhc2hpbmd0b24xEDAOBgNVBAcTB1JlZG1vbmQx
// SIG // HjAcBgNVBAoTFU1pY3Jvc29mdCBDb3Jwb3JhdGlvbjEy
// SIG // MDAGA1UEAxMpTWljcm9zb2Z0IFJvb3QgQ2VydGlmaWNh
// SIG // dGUgQXV0aG9yaXR5IDIwMTAwHhcNMjEwOTMwMTgyMjI1
// SIG // WhcNMzAwOTMwMTgzMjI1WjB8MQswCQYDVQQGEwJVUzET
// SIG // MBEGA1UECBMKV2FzaGluZ3RvbjEQMA4GA1UEBxMHUmVk
// SIG // bW9uZDEeMBwGA1UEChMVTWljcm9zb2Z0IENvcnBvcmF0
// SIG // aW9uMSYwJAYDVQQDEx1NaWNyb3NvZnQgVGltZS1TdGFt
// SIG // cCBQQ0EgMjAxMDCCAiIwDQYJKoZIhvcNAQEBBQADggIP
// SIG // ADCCAgoCggIBAOThpkzntHIhC3miy9ckeb0O1YLT/e6c
// SIG // BwfSqWxOdcjKNVf2AX9sSuDivbk+F2Az/1xPx2b3lVNx
// SIG // WuJ+Slr+uDZnhUYjDLWNE893MsAQGOhgfWpSg0S3po5G
// SIG // awcU88V29YZQ3MFEyHFcUTE3oAo4bo3t1w/YJlN8OWEC
// SIG // esSq/XJprx2rrPY2vjUmZNqYO7oaezOtgFt+jBAcnVL+
// SIG // tuhiJdxqD89d9P6OU8/W7IVWTe/dvI2k45GPsjksUZzp
// SIG // cGkNyjYtcI4xyDUoveO0hyTD4MmPfrVUj9z6BVWYbWg7
// SIG // mka97aSueik3rMvrg0XnRm7KMtXAhjBcTyziYrLNueKN
// SIG // iOSWrAFKu75xqRdbZ2De+JKRHh09/SDPc31BmkZ1zcRf
// SIG // NN0Sidb9pSB9fvzZnkXftnIv231fgLrbqn427DZM9itu
// SIG // qBJR6L8FA6PRc6ZNN3SUHDSCD/AQ8rdHGO2n6Jl8P0zb
// SIG // r17C89XYcz1DTsEzOUyOArxCaC4Q6oRRRuLRvWoYWmEB
// SIG // c8pnol7XKHYC4jMYctenIPDC+hIK12NvDMk2ZItboKaD
// SIG // IV1fMHSRlJTYuVD5C4lh8zYGNRiER9vcG9H9stQcxWv2
// SIG // XFJRXRLbJbqvUAV6bMURHXLvjflSxIUXk8A8FdsaN8cI
// SIG // FRg/eKtFtvUeh17aj54WcmnGrnu3tz5q4i6tAgMBAAGj
// SIG // ggHdMIIB2TASBgkrBgEEAYI3FQEEBQIDAQABMCMGCSsG
// SIG // AQQBgjcVAgQWBBQqp1L+ZMSavoKRPEY1Kc8Q/y8E7jAd
// SIG // BgNVHQ4EFgQUn6cVXQBeYl2D9OXSZacbUzUZ6XIwXAYD
// SIG // VR0gBFUwUzBRBgwrBgEEAYI3TIN9AQEwQTA/BggrBgEF
// SIG // BQcCARYzaHR0cDovL3d3dy5taWNyb3NvZnQuY29tL3Br
// SIG // aW9wcy9Eb2NzL1JlcG9zaXRvcnkuaHRtMBMGA1UdJQQM
// SIG // MAoGCCsGAQUFBwMIMBkGCSsGAQQBgjcUAgQMHgoAUwB1
// SIG // AGIAQwBBMAsGA1UdDwQEAwIBhjAPBgNVHRMBAf8EBTAD
// SIG // AQH/MB8GA1UdIwQYMBaAFNX2VsuP6KJcYmjRPZSQW9fO
// SIG // mhjEMFYGA1UdHwRPME0wS6BJoEeGRWh0dHA6Ly9jcmwu
// SIG // bWljcm9zb2Z0LmNvbS9wa2kvY3JsL3Byb2R1Y3RzL01p
// SIG // Y1Jvb0NlckF1dF8yMDEwLTA2LTIzLmNybDBaBggrBgEF
// SIG // BQcBAQROMEwwSgYIKwYBBQUHMAKGPmh0dHA6Ly93d3cu
// SIG // bWljcm9zb2Z0LmNvbS9wa2kvY2VydHMvTWljUm9vQ2Vy
// SIG // QXV0XzIwMTAtMDYtMjMuY3J0MA0GCSqGSIb3DQEBCwUA
// SIG // A4ICAQCdVX38Kq3hLB9nATEkW+Geckv8qW/qXBS2Pk5H
// SIG // ZHixBpOXPTEztTnXwnE2P9pkbHzQdTltuw8x5MKP+2zR
// SIG // oZQYIu7pZmc6U03dmLq2HnjYNi6cqYJWAAOwBb6J6Gng
// SIG // ugnue99qb74py27YP0h1AdkY3m2CDPVtI1TkeFN1JFe5
// SIG // 3Z/zjj3G82jfZfakVqr3lbYoVSfQJL1AoL8ZthISEV09
// SIG // J+BAljis9/kpicO8F7BUhUKz/AyeixmJ5/ALaoHCgRlC
// SIG // GVJ1ijbCHcNhcy4sa3tuPywJeBTpkbKpW99Jo3QMvOyR
// SIG // gNI95ko+ZjtPu4b6MhrZlvSP9pEB9s7GdP32THJvEKt1
// SIG // MMU0sHrYUP4KWN1APMdUbZ1jdEgssU5HLcEUBHG/ZPkk
// SIG // vnNtyo4JvbMBV0lUZNlz138eW0QBjloZkWsNn6Qo3GcZ
// SIG // KCS6OEuabvshVGtqRRFHqfG3rsjoiV5PndLQTHa1V1QJ
// SIG // sWkBRH58oWFsc/4Ku+xBZj1p/cvBQUl+fpO+y/g75LcV
// SIG // v7TOPqUxUYS8vwLBgqJ7Fx0ViY1w/ue10CgaiQuPNtq6
// SIG // TPmb/wrpNPgkNWcr4A245oyZ1uEi6vAnQj0llOZ0dFtq
// SIG // 0Z4+7X6gMTN9vMvpe784cETRkPHIqzqKOghif9lwY1NN
// SIG // je6CbaUFEMFxBmoQtB1VM1izoXBm8qGCA1gwggI+AgEB
// SIG // MIIBAaGB2aSB1jCB0zELMAkGA1UEBhMCVVMxEzARBgNV
// SIG // BAgTCldhc2hpbmd0b24xEDAOBgNVBAcTB1JlZG1vbmQx
// SIG // HjAcBgNVBAoTFU1pY3Jvc29mdCBDb3Jwb3JhdGlvbjEt
// SIG // MCsGA1UECxMkTWljcm9zb2Z0IElyZWxhbmQgT3BlcmF0
// SIG // aW9ucyBMaW1pdGVkMScwJQYDVQQLEx5uU2hpZWxkIFRT
// SIG // UyBFU046NDAxQS0wNUUwLUQ5NDcxJTAjBgNVBAMTHE1p
// SIG // Y3Jvc29mdCBUaW1lLVN0YW1wIFNlcnZpY2WiIwoBATAH
// SIG // BgUrDgMCGgMVAIRjRw/2u0NG0C1lRvSbhsYC0V7HoIGD
// SIG // MIGApH4wfDELMAkGA1UEBhMCVVMxEzARBgNVBAgTCldh
// SIG // c2hpbmd0b24xEDAOBgNVBAcTB1JlZG1vbmQxHjAcBgNV
// SIG // BAoTFU1pY3Jvc29mdCBDb3Jwb3JhdGlvbjEmMCQGA1UE
// SIG // AxMdTWljcm9zb2Z0IFRpbWUtU3RhbXAgUENBIDIwMTAw
// SIG // DQYJKoZIhvcNAQELBQACBQDsIlBAMCIYDzIwMjUwNzE2
// SIG // MTYyMjI0WhgPMjAyNTA3MTcxNjIyMjRaMHQwOgYKKwYB
// SIG // BAGEWQoEATEsMCowCgIFAOwiUEACAQAwBwIBAAICAlEw
// SIG // BwIBAAICEvEwCgIFAOwjocACAQAwNgYKKwYBBAGEWQoE
// SIG // AjEoMCYwDAYKKwYBBAGEWQoDAqAKMAgCAQACAwehIKEK
// SIG // MAgCAQACAwGGoDANBgkqhkiG9w0BAQsFAAOCAQEAd0Ae
// SIG // 4P1Ur3t20rGA0/3NhgdG7PIfkajMbOnopc7P7hEjb6UD
// SIG // G8b0xo70F7sSkbTQKSln0bLlqlZUjDivjIyYfp+0iH10
// SIG // JHsDN27z0iaYeOsrzkuxooZH6FRaRcp1AWyYNog+ey6y
// SIG // i7zrJ/6M2ifwVXFt8Bh7ov7dwRM1EGc/gj5DcFTjV6sf
// SIG // vEf2nlJp+b/XGWsi4LZsdLtgjsjELftqPbsjRUbCqYI9
// SIG // N4/nfUBhdNKDAmWqPV2DrFRcamPiXhXsVQeE9lZjoTbf
// SIG // 9BsqTgG3BeIBcE7qJnv4qbqzTRZLgQPT67R53b/+Yhog
// SIG // gv9xS21UjtvaqrW8TyXLTahnJ8lQzzGCBA0wggQJAgEB
// SIG // MIGTMHwxCzAJBgNVBAYTAlVTMRMwEQYDVQQIEwpXYXNo
// SIG // aW5ndG9uMRAwDgYDVQQHEwdSZWRtb25kMR4wHAYDVQQK
// SIG // ExVNaWNyb3NvZnQgQ29ycG9yYXRpb24xJjAkBgNVBAMT
// SIG // HU1pY3Jvc29mdCBUaW1lLVN0YW1wIFBDQSAyMDEwAhMz
// SIG // AAAB/tCowns0IQsBAAEAAAH+MA0GCWCGSAFlAwQCAQUA
// SIG // oIIBSjAaBgkqhkiG9w0BCQMxDQYLKoZIhvcNAQkQAQQw
// SIG // LwYJKoZIhvcNAQkEMSIEILr8+3LX5PT4dS5cu6b3T0IT
// SIG // LEJZLgSrRuLxwTI1dDijMIH6BgsqhkiG9w0BCRACLzGB
// SIG // 6jCB5zCB5DCBvQQgEYXM3fxTyJ8Y0fdptoT1qnPrxjht
// SIG // fvyNFrZArLcodHkwgZgwgYCkfjB8MQswCQYDVQQGEwJV
// SIG // UzETMBEGA1UECBMKV2FzaGluZ3RvbjEQMA4GA1UEBxMH
// SIG // UmVkbW9uZDEeMBwGA1UEChMVTWljcm9zb2Z0IENvcnBv
// SIG // cmF0aW9uMSYwJAYDVQQDEx1NaWNyb3NvZnQgVGltZS1T
// SIG // dGFtcCBQQ0EgMjAxMAITMwAAAf7QqMJ7NCELAQABAAAB
// SIG // /jAiBCC6/Pty1+T0+HUuXLum909CEyxCWS4Eq0bi8cEy
// SIG // NXQ4ozANBgkqhkiG9w0BAQsFAASCAgCXlzi2jtVB9k9a
// SIG // dlkQd8b50D3f6lP8qRF3Oi54aMFEg5hScLDkm9/WwqXx
// SIG // JPhgOzh9EVfaSMZO2aJBvStd4ZYY7/yspNqVjAq2SLJU
// SIG // /mLsyEK2pDI3ol8jgpwPuDWouW2ThoQvb3+58AJWJK/p
// SIG // ohf7Ih1cqkkmBcwHxM3gmg5CQWs3QHIeYHGy7ewJ3dCc
// SIG // sfAqlTUYghJg9wLcxgA2x0QaP2/3Iu0mXXjqjENjn1HX
// SIG // +mtz/2fEY/EnD7mOgEuXNltL/1YfhLxFp2afOpxEwg1T
// SIG // VMhJUp4jH3BuvKSMf4dutWNgRrCKY9pjeQRFjBPPEdmU
// SIG // xfRrbMbgzbC+a1zmO+zXcMhg1oUMjyzWDcJ0xfMUuLrd
// SIG // BXqZh246SgACrsNKFq8FJs9wyLW6ZeEGBcp7NfigAQsE
// SIG // LG+3IYFadshZj7cbpzm54GBWinidzR2aPxeNwcSaRmkU
// SIG // T+M9JLJYv7RYSdva4RbFmTUJA/+IIhxykveSdpvzLzQ6
// SIG // PJUlbi9QASn96n9y4MBCqBNmawfwNaIAIDGGYg9TbHzr
// SIG // BjBNEdGVqN/Ck6VxyLXcSYQGiVLmW93Z+LlNXEiPFhBC
// SIG // 1gd8ErBPnN6d6FPVfdSJ2/+7Z8ku/7fFAGV0aDbEjxZ2
// SIG // xO8tAZ8x4dgiCDh2xFBah8axljAFTjcD19CjvVcLx2A9
// SIG // KAFcLgNtvQ==
// SIG // End signature block