// =========================================================================
// INTEROP LEAFLET MAPS (OpenStreetMap + Polyline GPS + Estados de Senderismo + Voz)
// =========================================================================

window.LeafletInterop = {
    maps: {},
    markers: {},
    activePulseMarkers: {},
    speechSynth: window.speechSynthesis,
    currentUtterance: null,

    // Diccionario de Estados idéntico a la app móvil (Android / iOS)
    estadosInfo: {
        1: { nombre: 'Punto normal', color: '#1976D2', icon: '📍', badge: '1' },
        2: { nombre: 'Sitio de interés', color: '#2E7D32', icon: '📸', badge: '2' },
        3: { nombre: 'Bifurcación', color: '#5E35B1', icon: '🔀', badge: '3' },
        4: { nombre: 'Suelo flojo', color: '#8D6E63', icon: '⚠️', badge: '4' },
        5: { nombre: 'Cuidado', color: '#FBC02D', icon: '⚡', badge: '5' },
        6: { nombre: 'Alerta / Peligro', color: '#D32F2F', icon: '💀', badge: '6' },
        8: { nombre: 'Vehículo', color: '#607D8B', icon: '🚙', badge: '8' },
        9: { nombre: 'Refugio', color: '#4E342E', icon: '🏠', badge: '9' },
        10: { nombre: 'Comida', color: '#E65100', icon: '🥪', badge: '10' }
    },

    initMap: function (elementId, traza, puntos, dotnetHelper) {
        try {
            // Si el mapa ya existía en este contenedor, removerlo antes de recrear
            if (window.LeafletInterop.maps[elementId]) {
                window.LeafletInterop.maps[elementId].remove();
                delete window.LeafletInterop.maps[elementId];
            }

            window.LeafletInterop.markers[elementId] = [];

            const container = document.getElementById(elementId);
            if (!container) return false;

            // Coordenadas por defecto (Colima, México)
            let defaultLat = 19.2433;
            let defaultLng = -103.725;

            if (traza && traza.length > 0) {
                defaultLat = traza[0].latitud;
                defaultLng = traza[0].longitud;
            } else if (puntos && puntos.length > 0) {
                defaultLat = puntos[0].latitud;
                defaultLng = puntos[0].longitud;
            }

            const map = L.map(elementId, {
                zoomControl: true,
                attributionControl: false
            }).setView([defaultLat, defaultLng], 14);

            // Capa de tiles OpenStreetMap (estilo limpio y rápido)
            L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                maxZoom: 19
            }).addTo(map);

            const bounds = [];

            // 1. Dibujar traza GPS si existe
            if (traza && traza.length > 0) {
                const latlngs = traza.map(p => {
                    bounds.push([p.latitud, p.longitud]);
                    return [p.latitud, p.longitud];
                });

                // Línea de trayectoria en verde bosque de alto contraste
                L.polyline(latlngs, {
                    color: '#2E7D32',
                    weight: 5,
                    opacity: 0.9,
                    lineJoin: 'round',
                    lineCap: 'round'
                }).addTo(map);

                // Marcador de inicio (primer punto de traza)
                L.circleMarker([traza[0].latitud, traza[0].longitud], {
                    radius: 8,
                    fillColor: '#22c55e',
                    color: '#ffffff',
                    weight: 3,
                    fillOpacity: 1
                }).bindPopup("<b style='font-family:sans-serif;'>🏁 Inicio de Ruta</b>").addTo(map);

                // Marcador de fin (último punto de traza)
                const last = traza[traza.length - 1];
                L.circleMarker([last.latitud, last.longitud], {
                    radius: 8,
                    fillColor: '#ef4444',
                    color: '#ffffff',
                    weight: 3,
                    fillOpacity: 1
                }).bindPopup("<b style='font-family:sans-serif;'>🏁 Fin de Ruta</b>").addTo(map);
            }

            // 2. Dibujar marcadores interactivos con los estados de la app móvil
            if (puntos && puntos.length > 0) {
                puntos.forEach((p, idx) => {
                    bounds.push([p.latitud, p.longitud]);

                    const estInfo = p.es_fin_ruta
                        ? { nombre: 'Fin de ruta', color: '#D32F2F', icon: '🏁' }
                        : (window.LeafletInterop.estadosInfo[p.estado] || { nombre: 'Punto normal', color: '#1976D2', icon: '📍' });

                    const hasPhoto = p.foto_path && p.foto_path.trim().length > 0;
                    const cameraPill = hasPhoto ? `<span style="position:absolute; top:-6px; right:-6px; background:#f97316; color:#fff; font-size:10px; border-radius:50%; width:15px; height:15px; display:flex; align-items:center; justify-content:center; box-shadow:0 1px 3px rgba(0,0,0,0.4);">📸</span>` : '';

                    const iconHtml = `
                        <div class="senderismo-marker-pin" style="position:relative; width:30px; height:30px; background:${estInfo.color}; border:2.5px solid #ffffff; border-radius:50%; display:flex; align-items:center; justify-content:center; box-shadow:0 3px 8px rgba(0,0,0,0.5); font-size:14px; cursor:pointer; transition:transform 0.2s ease;">
                            <span>${estInfo.icon}</span>
                            ${cameraPill}
                        </div>
                    `;

                    const customDivIcon = L.divIcon({
                        className: 'senderismo-custom-pin',
                        html: iconHtml,
                        iconSize: [30, 30],
                        iconAnchor: [15, 15],
                        popupAnchor: [0, -16]
                    });

                    const marker = L.marker([p.latitud, p.longitud], { icon: customDivIcon }).addTo(map);

                    // Tooltip ligero al pasar el cursor (sin bloquear la vista del mapa)
                    marker.bindTooltip(`<b>Punto #${idx + 1}: ${estInfo.nombre}</b><br/>${p.descripcion || ''}`, {
                        direction: 'top',
                        offset: [0, -14],
                        opacity: 0.9
                    });

                    // Evento de clic sincronizado con Blazor
                    marker.on('click', () => {
                        window.LeafletInterop.highlightPoint(elementId, p.latitud, p.longitud);
                        if (dotnetHelper) {
                            dotnetHelper.invokeMethodAsync('OnPointSelectedFromMap', idx);
                        }
                    });

                    window.LeafletInterop.markers[elementId].push(marker);
                });
            }

            // Ajustar vista a la extensión de la ruta
            if (bounds.length > 0) {
                map.fitBounds(bounds, { padding: [35, 35] });
            }

            window.LeafletInterop.maps[elementId] = map;

            // Reajuste automático para evitar baldosas grises al abrir el popup
            setTimeout(() => {
                map.invalidateSize();
            }, 300);

            return true;
        } catch (e) {
            console.error("Error inicializando Leaflet:", e);
            return false;
        }
    },

    // Resaltar y centrar un punto seleccionado
    highlightPoint: function (elementId, lat, lng) {
        const map = window.LeafletInterop.maps[elementId];
        if (!map) return;

        // Remover halo pulsante anterior si existía
        if (window.LeafletInterop.activePulseMarkers[elementId]) {
            map.removeLayer(window.LeafletInterop.activePulseMarkers[elementId]);
            delete window.LeafletInterop.activePulseMarkers[elementId];
        }

        // Crear halo pulsante
        const pulseIcon = L.divIcon({
            className: 'senderismo-pulse-ring',
            html: `<div style="width:44px; height:44px; border:3px solid #38bdf8; background:rgba(56,189,248,0.25); border-radius:50%; animation:marker-pulse 1.4s infinite ease-out; pointer-events:none;"></div>`,
            iconSize: [44, 44],
            iconAnchor: [22, 22]
        });

        const pulseMarker = L.marker([lat, lng], { icon: pulseIcon, zIndexOffset: 1000 }).addTo(map);
        window.LeafletInterop.activePulseMarkers[elementId] = pulseMarker;

        // Mantener el mapa fijo: solo mover la cámara si el punto se sale de los bordes visibles
        if (!map.getBounds().contains([lat, lng])) {
            map.panTo([lat, lng], { animate: true, duration: 0.4 });
        }
    },

    // Seleccionar punto por índice desde Blazor
    selectPointByIndex: function (elementId, index, puntos) {
        if (!puntos || index < 0 || index >= puntos.length) return;
        const p = puntos[index];
        window.LeafletInterop.highlightPoint(elementId, p.latitud, p.longitud);
    },

    // Recalcular tamaño del contenedor (ideal cuando se abre el modal)
    invalidateSize: function (elementId) {
        setTimeout(() => {
            if (window.LeafletInterop.maps[elementId]) {
                window.LeafletInterop.maps[elementId].invalidateSize();
            }
        }, 150);
    },

    // Destruir mapa para evitar fugas de memoria
    destroyMap: function (elementId) {
        window.LeafletInterop.stopSpeaking();
        if (window.LeafletInterop.activePulseMarkers[elementId]) {
            delete window.LeafletInterop.activePulseMarkers[elementId];
        }
        if (window.LeafletInterop.markers[elementId]) {
            delete window.LeafletInterop.markers[elementId];
        }
        if (window.LeafletInterop.maps[elementId]) {
            window.LeafletInterop.maps[elementId].remove();
            delete window.LeafletInterop.maps[elementId];
        }
    },

    // =========================================================================
    // MÓDULO DE SÍNTESIS DE VOZ (Web Speech API para Recorrido Virtual)
    // =========================================================================
    speak: function (text) {
        try {
            if (!('speechSynthesis' in window)) {
                console.warn("La síntesis de voz no está soportada en este navegador.");
                return;
            }

            window.speechSynthesis.cancel(); // Detener cualquier locución previa

            const cleanText = text ? text.trim() : '';
            if (!cleanText) return;

            const utterance = new SpeechSynthesisUtterance(cleanText);
            utterance.rate = 1.0;  // Velocidad natural
            utterance.pitch = 1.0; // Tono natural
            utterance.lang = 'es-MX'; // Priorizar español México/Latinoamérica

            // Intentar elegir una voz en español
            const voices = window.speechSynthesis.getVoices();
            const esVoice = voices.find(v => v.lang.startsWith('es') || v.lang.includes('Spanish'));
            if (esVoice) {
                utterance.voice = esVoice;
            }

            window.LeafletInterop.currentUtterance = utterance;
            window.speechSynthesis.speak(utterance);
        } catch (e) {
            console.error("Error al reproducir voz:", e);
        }
    },

    stopSpeaking: function () {
        if ('speechSynthesis' in window) {
            window.speechSynthesis.cancel();
        }
    },

    // =========================================================================
    // MÓDULO PARA COPIAR Y DESCARGAR FOTOGRAFÍA (Excepción Expresa)
    // =========================================================================
    copyImageToClipboard: async function (imageUrl) {
        try {
            // 1. Intentar copiar como imagen PNG en el portapapeles si el navegador lo permite
            const response = await fetch(imageUrl);
            const blob = await response.blob();
            
            if (navigator.clipboard && window.ClipboardItem) {
                try {
                    // Convertir a PNG mediante canvas si viene en JPEG/WebP (requerimiento de Clipboard API)
                    const img = new Image();
                    img.crossOrigin = 'anonymous';
                    img.src = imageUrl;
                    await new Promise((res, rej) => {
                        img.onload = res;
                        img.onerror = rej;
                    });

                    const canvas = document.createElement('canvas');
                    canvas.width = img.naturalWidth;
                    canvas.height = img.naturalHeight;
                    const ctx = canvas.getContext('2d');
                    ctx.drawImage(img, 0, 0);

                    canvas.toBlob(async (pngBlob) => {
                        if (pngBlob) {
                            await navigator.clipboard.write([
                                new ClipboardItem({ 'image/png': pngBlob })
                            ]);
                        }
                    }, 'image/png');

                    return { success: true, message: "¡Imagen copiada al portapapeles!" };
                } catch (canvasErr) {
                    // Fallback directo a copiar la URL
                    await navigator.clipboard.writeText(imageUrl);
                    return { success: true, message: "¡Enlace de la fotografía copiado al portapapeles!" };
                }
            } else {
                await navigator.clipboard.writeText(imageUrl);
                return { success: true, message: "¡Enlace de la fotografía copiado al portapapeles!" };
            }
        } catch (err) {
            console.error("Error al copiar imagen:", err);
            // Fallback de texto seguro
            try {
                await navigator.clipboard.writeText(imageUrl);
                return { success: true, message: "¡Enlace copiado al portapapeles!" };
            } catch {
                return { success: false, message: "No se pudo copiar automáticamente. Usa clic derecho sobre la foto." };
            }
        }
    }
};

// Estilo dinámico de animación pulsante para el mapa
(function () {
    if (!document.getElementById('senderismo-pulse-style')) {
        const style = document.createElement('style');
        style.id = 'senderismo-pulse-style';
        style.innerHTML = `
            @keyframes marker-pulse {
                0% { transform: scale(0.6); opacity: 1; }
                100% { transform: scale(1.6); opacity: 0; }
            }
            .senderismo-marker-pin:hover {
                transform: scale(1.2) translateY(-2px);
                z-index: 999;
            }
        `;
        document.head.appendChild(style);
    }
})();
