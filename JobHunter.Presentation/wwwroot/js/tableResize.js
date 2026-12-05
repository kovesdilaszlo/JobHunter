const registrations = new WeakMap();

export function initialize(table) {
    if (!table || registrations.has(table)) {
        return;
    }

    let drag = null;

    function startResize(event) {
        const handle = event.target.closest(".column-resizer");

        if (!handle || event.button !== 0 || drag) {
            return;
        }

        const header = handle.closest("th");

        if (!header) {
            return;
        }

        event.preventDefault();
        event.stopPropagation();

        const headers = Array.from(
            table.querySelectorAll("thead th")
        );

        const widths = headers.map(
            item => item.getBoundingClientRect().width
        );

        const tableWidth =
            table.getBoundingClientRect().width;

        headers.forEach((item, index) => {
            item.style.width = `${widths[index]}px`;
        });

        table.classList.add("manual-column-widths");

        table.style.width = `${tableWidth}px`;

        drag = {
            handle,
            header,
            startX: event.clientX,
            startWidth: header.getBoundingClientRect().width,
            tableWidth,
            pointerId: event.pointerId
        };

        handle.setPointerCapture(event.pointerId);

        table.classList.add("is-resizing");
    }

    function resize(event) {
        if (!drag || drag.pointerId !== event.pointerId) {
            return;
        }

        const difference = event.clientX - drag.startX;

        const newWidth = Math.max(
            90,
            drag.startWidth + difference
        );

        const actualDifference =
            newWidth - drag.startWidth;

        drag.header.style.width = `${newWidth}px`;

        table.style.width =
            `${drag.tableWidth + actualDifference}px`;
    }

    function stopResize(event) {
        if (!drag || drag.pointerId !== event.pointerId) {
            return;
        }

        const currentDrag = drag;

        drag = null;

        if (currentDrag.handle.hasPointerCapture(
            currentDrag.pointerId)) {
            currentDrag.handle.releasePointerCapture(
                currentDrag.pointerId
            );
        }

        table.classList.remove("is-resizing");
    }

    function resetWidths(event) {
        if (!event.target.closest(".column-resizer")) {
            return;
        }

        event.preventDefault();
        event.stopPropagation();

        autoFit(table);
    }

    function preventSort(event) {
        if (event.target.closest(".column-resizer")) {
            event.preventDefault();
            event.stopPropagation();
        }
    }

    table.addEventListener("pointerdown", startResize);
    table.addEventListener("pointermove", resize);
    table.addEventListener("pointerup", stopResize);
    table.addEventListener("pointercancel", stopResize);
    table.addEventListener("lostpointercapture", stopResize);
    table.addEventListener("dblclick", resetWidths);
    table.addEventListener("click", preventSort, true);

    registrations.set(table, () => {
        table.removeEventListener(
            "pointerdown", startResize);

        table.removeEventListener(
            "pointermove", resize);

        table.removeEventListener(
            "pointerup", stopResize);

        table.removeEventListener(
            "pointercancel", stopResize);

        table.removeEventListener(
            "lostpointercapture", stopResize);

        table.removeEventListener(
            "dblclick", resetWidths);

        table.removeEventListener(
            "click", preventSort, true);
    });
}

export function autoFit(table) {
    if (!table) {
        return;
    }

    table.querySelectorAll("thead th").forEach(header => {
        header.style.removeProperty("width");
    });

    table.style.removeProperty("width");

    table.classList.remove("manual-column-widths");
    table.classList.remove("is-resizing");
}

export function dispose(table) {
    if (!table) {
        return;
    }

    const cleanup = registrations.get(table);

    if (cleanup) {
        cleanup();
        registrations.delete(table);
    }
}