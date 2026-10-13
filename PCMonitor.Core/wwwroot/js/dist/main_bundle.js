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

/***/ "./wwwroot/js/Module/CpuMetrics.js"
/*!*****************************************!*\
  !*** ./wwwroot/js/Module/CpuMetrics.js ***!
  \*****************************************/
(__unused_webpack_module, __webpack_exports__, __webpack_require__) {

eval("{__webpack_require__.r(__webpack_exports__);\n/* harmony export */ __webpack_require__.d(__webpack_exports__, {\n/* harmony export */   setupCpuElements: () => (/* binding */ setupCpuElements)\n/* harmony export */ });\n/* harmony import */ var _Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../Utils/additionalUtils */ \"./wwwroot/js/Utils/additionalUtils.js\");\n\nfunction setupCpuElements(cpu) {\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"pCpu\"), `${cpu.cpuLoad}%`);\n}\n\n\n//# sourceURL=webpack://asp.net/./wwwroot/js/Module/CpuMetrics.js?\n}");

/***/ },

/***/ "./wwwroot/js/Module/GpuMetrics.js"
/*!*****************************************!*\
  !*** ./wwwroot/js/Module/GpuMetrics.js ***!
  \*****************************************/
(__unused_webpack_module, __webpack_exports__, __webpack_require__) {

eval("{__webpack_require__.r(__webpack_exports__);\n/* harmony export */ __webpack_require__.d(__webpack_exports__, {\n/* harmony export */   setupGpuElements: () => (/* binding */ setupGpuElements)\n/* harmony export */ });\n/* harmony import */ var _Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../Utils/additionalUtils */ \"./wwwroot/js/Utils/additionalUtils.js\");\n\nfunction setupGpuElements(gpu) {\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"gpuName\"), `${gpu.gpuName}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"gpuLoad\"), `${gpu.gpuLoad}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"gpuTemperature\"), `${Math.round(gpu.gpuTemperature)}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"vramFree\"), `${gpu.gpuVRAM.vramFree}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"vramLoad\"), `${Math.round(gpu.gpuVRAM.vramLoad)}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"vramTemperature\"), `${gpu.gpuVRAM.vramTemperature}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"vramUsed\"), `${gpu.gpuVRAM.vramUsed} GB`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"vramTotal\"), `${gpu.gpuVRAM.vramTotal}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setProgressBar)(document.getElementById(\"vramProgress\"), gpu.gpuVRAM.vramLoad);\n}\n\n\n//# sourceURL=webpack://asp.net/./wwwroot/js/Module/GpuMetrics.js?\n}");

/***/ },

/***/ "./wwwroot/js/Module/MemoryMetrics.js"
/*!********************************************!*\
  !*** ./wwwroot/js/Module/MemoryMetrics.js ***!
  \********************************************/
(__unused_webpack_module, __webpack_exports__, __webpack_require__) {

eval("{__webpack_require__.r(__webpack_exports__);\n/* harmony export */ __webpack_require__.d(__webpack_exports__, {\n/* harmony export */   setupMemoryElements: () => (/* binding */ setupMemoryElements)\n/* harmony export */ });\n/* harmony import */ var _Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../Utils/additionalUtils */ \"./wwwroot/js/Utils/additionalUtils.js\");\n\nfunction setupMemoryElements(memory) {\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"memoryUsed\"), Math.round((memory.totalMemory - memory.availableMemory) * 10) / 10);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"memoryTotal\"), memory.totalMemory);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setProgressBar)(document.getElementById(\"memoryLoad\"), memory.memoryLoad);\n}\n\n\n//# sourceURL=webpack://asp.net/./wwwroot/js/Module/MemoryMetrics.js?\n}");

/***/ },

/***/ "./wwwroot/js/Module/StorageMetrics.js"
/*!*********************************************!*\
  !*** ./wwwroot/js/Module/StorageMetrics.js ***!
  \*********************************************/
(__unused_webpack_module, __webpack_exports__, __webpack_require__) {

eval("{__webpack_require__.r(__webpack_exports__);\n/* harmony export */ __webpack_require__.d(__webpack_exports__, {\n/* harmony export */   setupStorageElements: () => (/* binding */ setupStorageElements)\n/* harmony export */ });\nfunction setupStorageElements(storage) {\n    createCardStorage(storage);\n}\nfunction createCardStorage(storage) {\n    const template = document.getElementById(\"storageCardTemplate\");\n    const storageList = document.getElementById(\"storageList\");\n    if (storage.length < 0) {\n        return;\n    }\n    storageList.replaceChildren();\n    for (var item of storage) {\n        const card = template.content.cloneNode(true);\n        card.querySelector(\".storage-model\").textContent = item.model;\n        card.querySelector(\".storage-volume\").textContent = item.logicalDrive;\n        card.querySelector(\".storage-total-size\").textContent = `${item.totalSize} GiB`;\n        card.querySelector(\".storage-used\").textContent = `${item.usedSpace} GiB`;\n        card.querySelector(\".storage-free\").textContent = `${item.availableSpace} GiB`;\n        storageList.appendChild(card);\n    }\n}\n\n\n//# sourceURL=webpack://asp.net/./wwwroot/js/Module/StorageMetrics.js?\n}");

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

eval("{__webpack_require__.r(__webpack_exports__);\n/* harmony import */ var _Module_MemoryMetrics__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./Module/MemoryMetrics */ \"./wwwroot/js/Module/MemoryMetrics.js\");\n/* harmony import */ var _Module_CpuMetrics__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./Module/CpuMetrics */ \"./wwwroot/js/Module/CpuMetrics.js\");\n/* harmony import */ var _Module_GpuMetrics__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ./Module/GpuMetrics */ \"./wwwroot/js/Module/GpuMetrics.js\");\n/* harmony import */ var _Module_StorageMetrics__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! ./Module/StorageMetrics */ \"./wwwroot/js/Module/StorageMetrics.js\");\nvar __awaiter = (undefined && undefined.__awaiter) || function (thisArg, _arguments, P, generator) {\n    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }\n    return new (P || (P = Promise))(function (resolve, reject) {\n        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }\n        function rejected(value) { try { step(generator[\"throw\"](value)); } catch (e) { reject(e); } }\n        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }\n        step((generator = generator.apply(thisArg, _arguments || [])).next());\n    });\n};\n\n\n\n\nconst connection = new signalR.HubConnectionBuilder().withUrl(\"/metrics\").build();\ndocument.addEventListener('DOMContentLoaded', () => __awaiter(void 0, void 0, void 0, function* () {\n    connection.on(\"ReceiveMetrics\", (memory, cpu, gpu) => {\n        (0,_Module_MemoryMetrics__WEBPACK_IMPORTED_MODULE_0__.setupMemoryElements)(memory);\n        (0,_Module_CpuMetrics__WEBPACK_IMPORTED_MODULE_1__.setupCpuElements)(cpu);\n        (0,_Module_GpuMetrics__WEBPACK_IMPORTED_MODULE_2__.setupGpuElements)(gpu);\n    });\n    try {\n        yield connection.start();\n        (0,_Module_StorageMetrics__WEBPACK_IMPORTED_MODULE_3__.setupStorageElements)(yield connection.invoke(\"GetStorage\"));\n    }\n    catch (err) {\n        console.error(err);\n    }\n}));\ndocument.addEventListener('click', (event) => __awaiter(void 0, void 0, void 0, function* () {\n    const target = event.target.closest('#refreshStorage');\n    if (!target)\n        return;\n    (0,_Module_StorageMetrics__WEBPACK_IMPORTED_MODULE_3__.setupStorageElements)(yield connection.invoke(\"GetStorage\"));\n}));\n\n\n//# sourceURL=webpack://asp.net/./wwwroot/js/main.js?\n}");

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