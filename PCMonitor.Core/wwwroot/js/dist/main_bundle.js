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

eval("{__webpack_require__.r(__webpack_exports__);\n/* harmony export */ __webpack_require__.d(__webpack_exports__, {\n/* harmony export */   setCpuElements: () => (/* binding */ setCpuElements)\n/* harmony export */ });\n/* harmony import */ var _Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../Utils/additionalUtils */ \"./wwwroot/js/Utils/additionalUtils.js\");\n\nfunction setCpuElements(cpu) {\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"pCpu\"), `${cpu.cpuLoad}%`);\n}\n\n\n//# sourceURL=webpack://asp.net/./wwwroot/js/Module/CpuMetrics.js?\n}");

/***/ },

/***/ "./wwwroot/js/Module/GpuMetrics.js"
/*!*****************************************!*\
  !*** ./wwwroot/js/Module/GpuMetrics.js ***!
  \*****************************************/
(__unused_webpack_module, __webpack_exports__, __webpack_require__) {

eval("{__webpack_require__.r(__webpack_exports__);\n/* harmony export */ __webpack_require__.d(__webpack_exports__, {\n/* harmony export */   setGpuElements: () => (/* binding */ setGpuElements)\n/* harmony export */ });\n/* harmony import */ var _Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../Utils/additionalUtils */ \"./wwwroot/js/Utils/additionalUtils.js\");\n\nfunction setGpuElements(gpu) {\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"gpuName\"), `${gpu.gpuName}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"gpuLoad\"), `${gpu.gpuLoad}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"gpuTemperature\"), `${Math.round(gpu.gpuTemperature)}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"vramFree\"), `${gpu.gpuVRAM.vramFree}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"vramLoad\"), `${Math.round(gpu.gpuVRAM.vramLoad)}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"vramTemperature\"), `${gpu.gpuVRAM.vramTemperature}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"vramUsed\"), `${gpu.gpuVRAM.vramUsed} МБ`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"vramTotal\"), `${gpu.gpuVRAM.vramTotal}`);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setProgressBar)(document.getElementById(\"vramProgress\"), gpu.gpuVRAM.vramLoad);\n}\n\n\n//# sourceURL=webpack://asp.net/./wwwroot/js/Module/GpuMetrics.js?\n}");

/***/ },

/***/ "./wwwroot/js/Module/MemoryMetrics.js"
/*!********************************************!*\
  !*** ./wwwroot/js/Module/MemoryMetrics.js ***!
  \********************************************/
(__unused_webpack_module, __webpack_exports__, __webpack_require__) {

eval("{__webpack_require__.r(__webpack_exports__);\n/* harmony export */ __webpack_require__.d(__webpack_exports__, {\n/* harmony export */   setMemoryElements: () => (/* binding */ setMemoryElements)\n/* harmony export */ });\n/* harmony import */ var _Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ../Utils/additionalUtils */ \"./wwwroot/js/Utils/additionalUtils.js\");\n\nfunction setMemoryElements(memory) {\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"pAvailable\"), memory.availableMemory);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"pTotal\"), memory.totalMemory);\n    (0,_Utils_additionalUtils__WEBPACK_IMPORTED_MODULE_0__.setTextContent)(document.getElementById(\"pUsed\"), `${memory.memoryLoad}%`);\n}\n\n\n//# sourceURL=webpack://asp.net/./wwwroot/js/Module/MemoryMetrics.js?\n}");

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

eval("{__webpack_require__.r(__webpack_exports__);\n/* harmony import */ var _Module_MemoryMetrics__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! ./Module/MemoryMetrics */ \"./wwwroot/js/Module/MemoryMetrics.js\");\n/* harmony import */ var _Module_CpuMetrics__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! ./Module/CpuMetrics */ \"./wwwroot/js/Module/CpuMetrics.js\");\n/* harmony import */ var _Module_GpuMetrics__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ./Module/GpuMetrics */ \"./wwwroot/js/Module/GpuMetrics.js\");\n\n\n\nconst connection = new signalR.HubConnectionBuilder()\n    .withUrl(\"/metrics\")\n    .build();\ndocument.addEventListener('DOMContentLoaded', () => {\n    connection.on(\"ReceiveMetrics\", (memory, cpu, gpu) => {\n        (0,_Module_MemoryMetrics__WEBPACK_IMPORTED_MODULE_0__.setMemoryElements)(memory);\n        (0,_Module_CpuMetrics__WEBPACK_IMPORTED_MODULE_1__.setCpuElements)(cpu);\n        (0,_Module_GpuMetrics__WEBPACK_IMPORTED_MODULE_2__.setGpuElements)(gpu);\n    });\n    connection.start()\n        .catch(err => console.error(err));\n});\n\n\n//# sourceURL=webpack://asp.net/./wwwroot/js/main.js?\n}");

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