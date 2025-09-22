const conn = new signalR.HubConnectionBuilder().withUrl("/notificationhub").build();

document.querySelectorAll("button").forEach(btn => btn.disabled = true);

conn.start().then(() => {
    document.querySelectorAll("button").forEach(btn => btn.disabled = false);
}).catch(err => console.error(err.toString()))

conn.on("UpdateButtonStatus", (data) => {
    const btns = document.querySelectorAll(`.btn-${data.receiverId}`)
    btns.forEach(btn => {
        btn.innerText = data.status === "PENDING" ? "Cancel" : "Connect";
        btn.setAttribute("data-status", data.status == "NONE" ? "" : data.status);
    })
})

//connection.on("ReceiveNotification",(notification) => {
//    const notificationList = document.getElementById("notificationList");
//    const newNotification = document.createElement("li");
//    newNotification.innerText = notification;
//    notificationList.prepend(newNotification);
//    const notificationCount = document.getElementById("notificationCount");
//    notificationCount.innerText = parseInt(notificationCount.innerText) + 1;
//});))

conn.on("ReceiveNewFriendRequest", (status, senderId) => {
const containers = document.querySelectorAll(`.suggestionContainer-${senderId}`);
    if (status === "PENDING") {
        containers.forEach(container => {
            container.innerHTML = `
            <div>
                <button class="btn btn-primary btn-sm btn-accept-${senderId}" style="outline:none; box-shadow:none;" onclick="acceptRequest('${senderId}')">Accept</button>
                <button  class="btn btn-secondary btn-sm btn-reject-${senderId}" style="outline:none; box-shadow:none;" onclick="rejectRequest('${senderId}')">Reject</button>
            </div>
        `;
        })
    }
    Swal.fire({
        toast: true,
        position: 'top-end',
        icon: 'info',
        title: 'You got a new notification!',
        showConfirmButton: false,
        timer: 4000,
        timerProgressBar: true
    });
})

conn.on("ReceiveCancelFriendRequest", (senderId) => {
    const containers = document.querySelectorAll(`.suggestionContainer-${senderId}`);
    containers.forEach(container => {
        container.innerHTML = `
            <div>
                <button  data-receiver-id="${senderId}" data-status="" class="btn btn-primary btn-sm btn-${senderId}" style="outline:none; box-shadow:none;" onclick="toggleSendFriendRequest(this)">Connect</button>
            </div>`
    })
})


conn.on("friendRequestAcceptedOnSenderSide", (status, userId) => {
    const containers = document.querySelectorAll(`.suggestionContainer-${userId}`);
    containers.forEach(container => {
        container.innerHTML = `
            <div>
                <button  class="btn btn-primary btn-sm" style="outline:none; box-shadow:none;" >Connected</button>
            </div>`
    })
    Swal.fire({
        toast: true,
        position: 'top-end',
        icon: 'info',
        title: 'You got a new notification!',
        showConfirmButton: false,
        timer: 4000,
        timerProgressBar: true
    });
})

conn.on("friendRequestAcceptedOnReceiverSide", (status, userId) => {
    const containers = document.querySelectorAll(`.suggestionContainer-${userId}`);
    containers.forEach(container => {
        container.innerHTML = `
            <div>
                <button  class="btn btn-primary btn-sm" style="outline:none; box-shadow:none;" >Connected</button>
            </div>`
    })
})


conn.on("friendRequestRejectedOnSenderSide", (userId) => {
    const containers = document.querySelectorAll(`.suggestionContainer-${userId}`);
    containers.forEach(container => {
        container.innerHTML = `
            <div>
               
              <button  data-receiver-id="${userId}" data-status="" class="btn btn-primary btn-sm btn-${userId}" style="outline:none; box-shadow:none;" onclick="toggleSendFriendRequest(this)">Connect</button>
            </div>`
    })
})

conn.on("friendRequestRejectedOnReceiverSide", (userId) => {
    const containers = document.querySelectorAll(`.suggestionContainer-${userId}`);
    containers.forEach(container => {
        container.innerHTML = `
            <div>
               
              <button data-receiver-id="${userId}" data-status="" class="btn btn-primary btn-sm btn-${userId}" style="outline:none; box-shadow:none;" onclick="toggleSendFriendRequest(this)">Connect</button>
            </div>`
    })
  
})


function toggleSendFriendRequest(button) {

    const receiverId = button.getAttribute("data-receiver-id");
    const status = button.getAttribute("data-status");

 
    if (status == "") {
        conn.invoke("SendFriendRequest", receiverId)
    }
    if (status == "PENDING") {
        conn.invoke("CancelFriendRequest", receiverId)
    }

}


function acceptRequest(senderId) {
    conn.invoke("acceptFriendRequest", senderId);
}

function rejectRequest(senderId) {
    conn.invoke("rejectFriendRequest", senderId);
}


