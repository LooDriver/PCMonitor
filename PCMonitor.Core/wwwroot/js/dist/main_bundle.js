/*
 * ATTENTION: The "eval" devtool has been used (maybe by default in mode: "development").
 * This devtool is neither made for production nor for readable output files.
 * It uses "eval()" calls to create a separate source file in the browser devtools.
 * If you are trying to read the output file, select a different devtool (https://webpack.js.org/configuration/devtool/)
 * or disable the default devtool with "devtool: false".
 * If you are looking for production-ready output files, see mode: "production" (https://webpack.js.org/configuration/mode/).
 */
/******/ (() => { // webpackBootstrap
/******/ 	"use strict";
/******/ 	var __webpack_modules__ = ({

/***/ "./wwwroot/js/DTO/MetricsDTO.js"
/*!**************************************!*\
  !*** ./wwwroot/js/DTO/MetricsDTO.js ***!
  \**************************************/
(__unused_webpack_module, __webpack_exports__, __webpack_require__) {

eval("{__webpack_require__.r(__webpack_exports__);\n/* harmony export */ __webpack_require__.d(__webpack_exports__, {\n/* harmony export */   MetricsStatus: () => (/* binding */ MetricsStatus)\n/* harmony export */ });\nvar MetricsStatus;\n(function (MetricsStatus) {\n    MetricsStatus[\"Available\"] = \"Available\";\n    MetricsStatus[\"Unavailable\"] = \"Unavailable\";\n})(MetricsStatus || (MetricsStatus = {}));\n\n\n//# sourceURL=webpack://asp.net/./wwwroot/js/DTO/MetricsDTO.js?\n}");

/***/ },

/***/ "./wwwroot/js/Metrics.js"
/*!*******************************!*\
  !*** ./wwwroot/js/Metrics.js ***!
  \*******************************/
(__unused_webpack_module, __webpack_exports__, __webpack_require__) {

eval("{__webpack_require__.r(__webpack_exports__);\n/* harmony export */ __webpack_require__.d(__webpack_exports__, {\n/* harmony export */   updateMetrics: () => (/* binding */ updateMetrics),\n/* harmony export */   updateStorageMetrics: () => (/* binding */ updateStorageMetrics)\n/* harmony export */ });\n/* harmony import */ var _DTO_MetricsDTO__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./DTO/MetricsDTO */ \"./wwwroot/js/DTO/MetricsDTO.js\");\n/* harmony import */ var _Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./Utils/additionalUtils */ \"./wwwroot/js/Utils/additionalUtils.js\");\n\n\nfunction updateMetrics(metrics) {\n    updateCpuMetrics(metrics.cpu);\n    updateGpuMetrics(metrics.gpu);\n    updateMemoryMetrics(metrics.memory);\n}\nfunction updateStorageMetrics(storage) {\n    createCardStorage(storage);\n}\nfunction updateMetricStatus(metric, status, message) {\n    const element = document.querySelector(`[data-metric-status=\"${metric}\"]`);\n    if (!element)\n        return;\n    element.classList.remove(\"metric-state--loading\", \"metric-state--available\", \"metric-state--unavailable\", \"metric-state--error\");\n    switch (status) {\n        case _DTO_MetricsDTO__WEBPACK_IMPORTED_MODULE_0__.MetricsStatus.Available:\n            element.classList.add(\"metric-state--available\");\n            element.textContent = \"Доступно\";\n            break;\n        case _DTO_MetricsDTO__WEBPACK_IMPORTED_MODULE_0__.MetricsStatus.Unavailable:\n            element.classList.add(\"metric-state--unavailable\");\n            element.textContent = message !== null && message !== void 0 ? message : \"Недоступно\";\n            break;\n        case \"Error\":\n            element.classList.add(\"metric-state--error\");\n            element.textContent = message !== null && message !== void 0 ? message : \"Ошибка\";\n            break;\n        default:\n            element.classList.add(\"metric-state--loading\");\n            element.textContent = \"Ожидание данных\";\n            break;\n    }\n}\nfunction showUnavailableValue(elementId) {\n    const element = document.getElementById(elementId);\n    if (element) {\n        element.textContent = \"—\";\n        element.classList.add(\"metric-value--unavailable\");\n    }\n}\nfunction showAvailableValue(elementId) {\n    const element = document.getElementById(elementId);\n    element === null || element === void 0 ? void 0 : element.classList.remove(\"metric-value--unavailable\");\n    return element;\n}\nfunction updateCpuMetrics(cpu) {\n    updateMetricStatus(\"cpu\", cpu.status);\n    if (cpu.status === _DTO_MetricsDTO__WEBPACK_IMPORTED_MODULE_0__.MetricsStatus.Available) {\n        const value = showAvailableValue(\"pCpu\");\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setTextContent)(value, `${cpu.load.toFixed(2)}%`);\n    }\n    else {\n        showUnavailableValue(\"pCpu\");\n    }\n}\nfunction updateGpuMetrics(gpu) {\n    updateMetricStatus(\"gpu-load\", gpu.status);\n    updateMetricStatus(\"gpu-temperature\", gpu.status);\n    updateMetricStatus(\"vram\", gpu.status);\n    if (gpu.status === _DTO_MetricsDTO__WEBPACK_IMPORTED_MODULE_0__.MetricsStatus.Available) {\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setTextContent)(showAvailableValue(\"gpuName\"), gpu.model);\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setTextContent)(showAvailableValue(\"gpuLoad\"), `${gpu.load}`);\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setTextContent)(showAvailableValue(\"gpuTemperature\"), `${Math.round(gpu.temperature)}`);\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setTextContent)(showAvailableValue(\"vramFree\"), `${gpu.vram.vramFree}`);\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setTextContent)(showAvailableValue(\"vramLoad\"), `${Math.round(gpu.vram.vramLoad)}`);\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setTextContent)(showAvailableValue(\"vramTemperature\"), `${gpu.vram.vramTemperature}`);\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setTextContent)(showAvailableValue(\"vramUsed\"), `${gpu.vram.vramUsed}`);\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setTextContent)(showAvailableValue(\"vramTotal\"), `${gpu.vram.vramTotal}`);\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setProgressBar)(document.getElementById(\"vramProgress\"), gpu.vram.vramLoad);\n    }\n    else {\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setTextContent)(document.getElementById(\"gpuName\"), \"Данные видеокарты недоступны\");\n        [\n            \"gpuLoad\",\n            \"gpuTemperature\",\n            \"vramFree\",\n            \"vramLoad\",\n            \"vramTemperature\",\n            \"vramUsed\",\n            \"vramTotal\"\n        ].forEach(showUnavailableValue);\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setProgressBar)(document.getElementById(\"vramProgress\"), 0);\n    }\n}\nfunction updateMemoryMetrics(memory) {\n    updateMetricStatus(\"memory\", memory.status);\n    if (memory.status === _DTO_MetricsDTO__WEBPACK_IMPORTED_MODULE_0__.MetricsStatus.Available) {\n        const usedElement = showAvailableValue(\"memoryUsed\");\n        const totalElement = showAvailableValue(\"memoryTotal\");\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setTextContent)(usedElement, Math.round((memory.total - memory.available) * 10) / 10);\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setTextContent)(totalElement, memory.total.toFixed(2));\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setProgressBar)(document.getElementById(\"memoryLoad\"), memory.load);\n    }\n    else {\n        showUnavailableValue(\"memoryUsed\");\n        showUnavailableValue(\"memoryTotal\");\n        (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_1__.setProgressBar)(document.getElementById(\"memoryLoad\"), 0);\n    }\n}\nfunction createCardStorage(storage) {\n    const template = document.getElementById(\"storageCardTemplate\");\n    const storageList = document.getElementById(\"storageList\");\n    if (!template || !storageList)\n        return;\n    storageList.replaceChildren();\n    const availableStorage = storage.filter(item => item.status === _DTO_MetricsDTO__WEBPACK_IMPORTED_MODULE_0__.MetricsStatus.Available);\n    if (availableStorage.length === 0) {\n        const message = document.createElement(\"div\");\n        message.className = \"col-12\";\n        const unavailable = storage.length > 0;\n        message.innerHTML = `\n            <div class=\"metric-empty-state\">\n                <span class=\"metric-empty-state__icon\">${unavailable ? \"!\" : \"…\"}</span>\n                <div>\n                    <div class=\"metric-empty-state__title\">\n                        ${unavailable ? \"Информация о накопителях недоступна\" : \"Накопители не обнаружены\"}\n                    </div>\n                    <p>\n                        ${unavailable\n            ? \"Не удалось получить данные ни об одном накопителе.\"\n            : \"Система не вернула список доступных накопителей.\"}\n                    </p>\n                </div>\n            </div>`;\n        storageList.appendChild(message);\n        return;\n    }\n    for (const item of availableStorage) {\n        const card = template.content.cloneNode(true);\n        card.querySelector(\".storage-model\").textContent =\n            item.model || \"Модель не определена\";\n        card.querySelector(\".storage-volume\").textContent =\n            item.logicalDrive;\n        card.querySelector(\".storage-total-size\").textContent =\n            `${item.totalSize.toFixed(2)} GiB`;\n        card.querySelector(\".storage-used\").textContent =\n            `${item.usedSpace.toFixed(2)} GiB`;\n        card.querySelector(\".storage-free\").textContent =\n            `${item.availableSpace.toFixed(2)} GiB`;\n        storageList.appendChild(card);\n    }\n}\n\n\n//# sourceURL=webpack://asp.net/./wwwroot/js/Metrics.js?\n}");

/***/ },

/***/ "./wwwroot/js/Utils/additionalUtils.js"
/*!*********************************************!*\
  !*** ./wwwroot/js/Utils/additionalUtils.js ***!
  \*********************************************/
(__unused_webpack_module, __webpack_exports__, __webpack_require__) {

eval("{__webpack_require__.r(__webpack_exports__);\n/* harmony export */ __webpack_require__.d(__webpack_exports__, {\n/* harmony export */   setProgressBar: () => (/* binding */ setProgressBar),\n/* harmony export */   setTextContent: () => (/* binding */ setTextContent)\n/* harmony export */ });\nfunction setTextContent(element, data) {\n    if (element)\n        element.textContent = data;\n}\nfunction setProgressBar(element, value) {\n    if (element) {\n        element.style.width = `${value}%`;\n    }\n}\n\n\n//# sourceURL=webpack://asp.net/./wwwroot/js/Utils/additionalUtils.js?\n}");

/***/ },

/***/ "./wwwroot/js/main.js"
/*!****************************!*\
  !*** ./wwwroot/js/main.js ***!
  \****************************/
(__unused_webpack_module, __webpack_exports__, __webpack_require__) {

eval("{__webpack_require__.r(__webpack_exports__);\n/* harmony import */ var _Metrics__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./Metrics */ \"./wwwroot/js/Metrics.js\");\nvar __awaiter = (undefined && undefined.__awaiter) || function (thisArg, _arguments, P, generator) {\n    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }\n    return new (P || (P = Promise))(function (resolve, reject) {\n        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }\n        function rejected(value) { try { step(generator[\"throw\"](value)); } catch (e) { reject(e); } }\n        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }\n        step((generator = generator.apply(thisArg, _arguments || [])).next());\n    });\n};\n\nconst connection = new signalR.HubConnectionBuilder().withUrl(\"/metrics\").build();\ndocument.addEventListener('DOMContentLoaded', () => __awaiter(void 0, void 0, void 0, function* () {\n    connection.on(\"ReceiveMetrics\", (data) => {\n        (0,_Metrics__WEBPACK_IMPORTED_MODULE_0__.updateMetrics)(data);\n    });\n    try {\n        yield connection.start();\n        (0,_Metrics__WEBPACK_IMPORTED_MODULE_0__.updateStorageMetrics)(yield connection.invoke(\"GetStorage\"));\n    }\n    catch (err) {\n        console.error(err);\n    }\n}));\ndocument.addEventListener('click', (event) => __awaiter(void 0, void 0, void 0, function* () {\n    const target = event.target.closest('#refreshStorage');\n    if (!target)\n        return;\n    (0,_Metrics__WEBPACK_IMPORTED_MODULE_0__.updateStorageMetrics)(yield connection.invoke(\"GetStorage\"));\n}));\n\n\n//# sourceURL=webpack://asp.net/./wwwroot/js/main.js?\n}");

/***/ }

/******/ 	});
/************************************************************************/
/******/ 	// The module cache
/******/ 	const __webpack_module_cache__ = {};
/******/ 	
/******/ 	// The require function
/******/ 	function __webpack_require__(moduleId) {
/******/ 		// Check if module is in cache
/******/ 		const cachedModule = __webpack_module_cache__[moduleId];
/******/ 		if (cachedModule !== undefined) {
/******/ 			return cachedModule.exports;
/******/ 		}
/******/ 		// Create a new module (and put it into the cache)
/******/ 		const module = __webpack_module_cache__[moduleId] = {
/******/ 			// no module.id needed
/******/ 			// no module.loaded needed
/******/ 			exports: {}
/******/ 		};
/******/ 	
/******/ 		// Execute the module function
/******/ 		if (!(moduleId in __webpack_modules__)) {
/******/ 			delete __webpack_module_cache__[moduleId];
/******/ 			const e = new Error("Cannot find module '" + moduleId + "'");
/******/ 			e.code = 'MODULE_NOT_FOUND';
/******/ 			throw e;
/******/ 		}
/******/ 		__webpack_modules__[moduleId](module, module.exports, __webpack_require__);
/******/ 	
/******/ 		// Return the exports of the module
/******/ 		return module.exports;
/******/ 	}
/******/ 	
/************************************************************************/
/******/ 	/* webpack/runtime/define property getters */
/******/ 	// define getter/value functions for harmony exports
/******/ 	__webpack_require__.d = (exports, definition) => {
/******/ 		for(var key in definition) {
/******/ 			if(__webpack_require__.o(definition, key) && !__webpack_require__.o(exports, key)) {
/******/ 				Object.defineProperty(exports, key, { enumerable: true, get: definition[key] });
/******/ 			}
/******/ 		}
/******/ 	};
/******/ 	
/******/ 	/* webpack/runtime/hasOwnProperty shorthand */
/******/ 	__webpack_require__.o = (obj, prop) => (Object.prototype.hasOwnProperty.call(obj, prop));
/******/ 	
/******/ 	/* webpack/runtime/make namespace object */
/******/ 	// define __esModule on exports
/******/ 	__webpack_require__.r = (exports) => {
/******/ 		Object.defineProperty(exports, Symbol.toStringTag, { value: 'Module' });
/******/ 		Object.defineProperty(exports, '__esModule', { value: true });
/******/ 	};
/******/ 	
/************************************************************************/
/******/ 	
/******/ 	// startup
/******/ 	// Load entry module and return exports
/******/ 	// This entry module can't be inlined because the eval devtool is used.
/******/ 	let __webpack_exports__ = __webpack_require__("./wwwroot/js/main.js");
/******/ 	
/******/ })()
;