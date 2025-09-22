const chatConn = new signalR.HubConnectionBuilder().withUrl("/chathub").build();

document.addEventListener("DOMContentLoaded", function () {
    const container = document.querySelector(".chatContainer");
    container.scrollTop = container.scrollHeight;
});

const msgTextArea = document.getElementById("msgTextArea");
const receiverId = document.getElementById("receiverId")

chatConn.start()
    .then(() => {
        console.log("SignalR connected");

        // Now it's safe to invoke hub methods
        msgTextArea.addEventListener("keydown", (e) => {
            if (e.key === "Enter" && !e.shiftKey) {
                e.preventDefault();
                if (!msgTextArea.value.trim())
                    return;

                sendMessage(msgTextArea.value, receiverId.value)

                msgTextArea.value = ""

            }
        })


    })
    .catch(err => console.error("Connection failed:", err));



function sendMessage(msg, receiverId) {

    chatConn.invoke("SendMessage", msg, receiverId)
}



chatConn.on("OnMessageSend", (data) => {
    const senderChatContainer = document.getElementById(data.senderId);
    if (!senderChatContainer) {
        console.log(senderChatContainer)

    }
    const senderDiv = document.createElement("div");
    senderDiv.className = "d-flex mb-3 justify-content-end"
    const senderInnerDiv = document.createElement("div")
    senderInnerDiv.className = "bg-primary text-white rounded-pill px-3 py-2 position-relative"
    senderInnerDiv.style = "max-width: 70%;"
    const msgDiv = document.createElement("div")
    msgDiv.className = "pe-5"
    msgDiv.innerText=data.message
    const time = document.createElement("small")
    time.className = "position-absolute bottom-0 end-0 pe-2 pb-1"
    time.style = "font-size: 0.7rem;opacity: 0.8;"
    time.innerText = new Date(data.timestamp).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', hour12:false });
    senderInnerDiv.appendChild(time);
    senderInnerDiv.appendChild(msgDiv);
    senderDiv.appendChild(senderInnerDiv);
    senderChatContainer.appendChild(senderDiv);
    senderChatContainer.scrollTop = senderChatContainer.scrollHeight;

})



chatConn.on("OnReceiveMessage", (data) => {
    const receiverChatContainer = document.getElementById(data.receiverId);

    if (!receiverChatContainer) {
        return

    }
    const receiverDiv = document.createElement("div");
    receiverDiv.className = "d-flex mb-3 justify-content-start"
    const receiverInnerDiv = document.createElement("div")
    receiverInnerDiv.className = "bg-light text-dark border rounded-pill px-3 py-2 position-relative"
    receiverInnerDiv.style = "max-width: 70%;"
    const msgDivR = document.createElement("div")
    msgDivR.className = "pe-5"
    msgDivR.innerText = data.message
    const timeR = document.createElement("small")
    timeR.className = "position-absolute bottom-0 end-0 pe-2 pb-1 text-muted"
    timeR.style = "font-size: 0.7rem;"
    timeR.innerText = new Date(data.timestamp).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', hour12:false });
    receiverInnerDiv.appendChild(timeR)
    receiverInnerDiv.appendChild(msgDivR)
    receiverDiv.appendChild(receiverInnerDiv)
    receiverChatContainer.appendChild(receiverDiv)
    receiverChatContainer.scrollTop = receiverChatContainer.scrollHeight;
})



