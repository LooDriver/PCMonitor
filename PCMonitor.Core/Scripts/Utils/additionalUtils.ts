export function setTextContent(element: HTMLElement, data: any) {
    if (element) element.textContent = data;
}
export function setProgressBar(element: HTMLElement, value: number) {
    if (element) {
        element.style.width = `${value}%`;
    }
}