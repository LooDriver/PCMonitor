export function setTextContent(element, data) {
    if (element)
        element.textContent = data;
}
export function setProgressBar(element, value) {
    if (element) {
        element.style.width = `${value}%`;
    }
}
