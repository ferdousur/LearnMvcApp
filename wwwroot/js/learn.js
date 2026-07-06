
document.getElementById("submitBtn").addEventListener("click", function () {
    const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
    const message = document.getElementById("messageInput").value;

    axios.post("/Home/SubmitFeedbackAjax", 
        { message: message },
        { headers: { "RequestVerificationToken": token } }
    )
    .then((response) => {
        document.getElementById("result").innerText = 
            "সফল: " + response.data.receivedMessage;
    })
    .catch((error) => {
        document.getElementById("result").innerText = "Error হয়েছে!";
        console.log(error);
    });
});








