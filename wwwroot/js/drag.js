// drag and drop for the settings list
var list = document.getElementById("moveList");
var dragged = null;

list.ondragstart = function (e) {
    dragged = e.target.closest("li");
};

list.ondragover = function (e) {
    e.preventDefault();
};

list.ondrop = function (e) {
    e.preventDefault();
    var target = e.target.closest("li");

    if (target == null) {
        return;
    }
    if (dragged == null) {
        return;
    }
    if (target == dragged) {
        return;
    }

    var items = [];
    for (var i = 0; i < list.children.length; i++) {
        items.push(list.children[i]);
    }

    var from = items.indexOf(dragged);
    var to = items.indexOf(target);

    if (from < to) {
        list.insertBefore(dragged, target.nextSibling);
    } else {
        list.insertBefore(dragged, target);
    }
};
