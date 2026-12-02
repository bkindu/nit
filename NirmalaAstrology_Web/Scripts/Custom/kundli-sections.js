/**
 * Client mirror of KundliSectionCatalog.GetVisibleSections(role).
 * Screen may use this for progressive disclosure; SERVER still strips admin data.
 */
(function (root) {
    'use strict';

    var PUBLIC = [
        'birthData', 'calendarical', 'suryodayaPanchang', 'taatkalikPanchang',
        'horaChakram', 'ghatChakram', 'miscellaneous', 'nirayanaGrahaSpasta',
        'lagnaChart', 'keyDetails', 'housePlanetStrength'
    ];
    var ADMIN_ONLY = [
        'databaseReadings', 'nakshatraCharanReading', 'birthRashiReading',
        'lagnaHouseReading', 'ganitChain', 'ashtakavarga', 'varga16', 'bhavaDasha'
    ];

    function normalizeRole(role) {
        role = String(role || 'Guest');
        if (/^admin$/i.test(role)) return 'Admin';
        if (/^(user|public)$/i.test(role)) return 'User';
        return 'Guest';
    }

    function getVisibleSections(role) {
        role = normalizeRole(role);
        if (role === 'Admin') return PUBLIC.concat(ADMIN_ONLY);
        return PUBLIC.slice();
    }

    function canSee(role, sectionKey) {
        return getVisibleSections(role).indexOf(sectionKey) >= 0;
    }

    root.KundliSections = {
        getVisibleSections: getVisibleSections,
        canSee: canSee,
        normalizeRole: normalizeRole,
        FULL_WIDTH: ['nakshatraCharanReading', 'databaseReadings', 'birthRashiReading', 'lagnaHouseReading']
    };
}(window));
