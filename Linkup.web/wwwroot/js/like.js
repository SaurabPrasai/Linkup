const connection = new signalR.HubConnectionBuilder().withUrl("/likehub").build();

document.querySelectorAll("button").disabled = true;

connection.start().then(() => {
    document.querySelectorAll("button").disabled = false;
}).catch(err => console.error(err.toString()))

connection.on("ReceiveLikeUpdate", (postId, likeCount) => {
    document.getElementById(`likeCount-${postId}`).innerText = `(${likeCount})`
});

function likePost(postId, userId) {
    connection.invoke("ToggleLike", postId, userId)
        .catch(err => console.error(err.toString()));
}
