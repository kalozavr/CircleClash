// calculate the HMAC again in the browser and compare it with the fingerprint
document.getElementById("verify").onclick = async function () {
    var key = document.getElementById("keyText").textContent;
    var computerMove = document.getElementById("cpuMove").textContent;
    var fingerprint = document.getElementById("fingerprint").textContent;

    var parts = key.match(/../g);
    var keyBytes = new Uint8Array(parts.length);
    for (var i = 0; i < parts.length; i++) {
        keyBytes[i] = parseInt(parts[i], 16);
    }

    var cryptoKey = await crypto.subtle.importKey("raw", keyBytes, { name: "HMAC", hash: "SHA-256" }, false, ["sign"]);
    var sig = new Uint8Array(await crypto.subtle.sign("HMAC", cryptoKey, new TextEncoder().encode(computerMove)));

    var hex = "";
    for (var j = 0; j < sig.length; j++) {
        hex += sig[j].toString(16).padStart(2, "0");
    }
    hex = hex.toUpperCase();

    if (hex == fingerprint) {
        document.getElementById("verifyText").textContent = "Match: the computer did not change its move.";
    } else {
        document.getElementById("verifyText").textContent = "Mismatch!";
    }
};