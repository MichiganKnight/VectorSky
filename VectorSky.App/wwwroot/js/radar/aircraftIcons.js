const profiles = {
    generic: {
        length: 54, body: 8, span: 50
    },

    // Boeing

    b737: {
        length: 54, body: 7, span: 50, sweep: 14
    },

    b737max: {
        length: 56, body: 7, span: 53, sweep: 15, engineWidth: 7
    },

    b757: {
        length: 62, body: 7, span: 50, sweep: 16
    },

    b767: {
        length: 58, body: 10, span: 55, sweep: 15
    },

    b777: {
        length: 62, body: 11, span: 60, sweep: 18, engineWidth: 8
    },

    b787: {
        length: 60, body: 10, span: 61, sweep: 20, engineWidth: 7
    },

    b747: {
        length: 62, body: 11, span: 61, sweep: 18, engines: 4
    },

    // Airbus

    a319: {
        length: 46, body: 8, span: 48, sweep: 13
    },

    a320: {
        length: 52, body: 8, span: 50, sweep: 13
    },

    a320neo: {
        length: 52, body: 8, span: 52, sweep: 14, engineWidth: 7
    },

    a321: {
        length: 60, body: 8, span: 50, sweep: 14
    },

    a220: {
        length: 49, body: 7, span: 51, sweep: 13
    },

    a330: {
        length: 59, body: 10, span: 57, sweep: 17
    },

    a340: {
        length: 62, body: 10, span: 58, sweep: 17, engines: 4
    },

    a350: {
        length: 61, body: 11, span: 62, sweep: 19, engineWidth: 8
    },

    a380: {
        length: 62, body: 14, span: 62, sweep: 17, engines: 4, tailSpan: 29
    },

    // Regional Aircraft

    embraer: { length: 49, body: 6, span: 44, sweep: 12 },

    "regional-jet": {
        length: 50, body: 6, span: 42, sweep: 13, rearEngines: true
    },

    "rear-engine": {
        length: 60, body: 7, span: 45, sweep: 16, rearEngines: true
    },

    // Turboprops

    atr: {
        length: 51, body: 7, span: 54, sweep: 3, propellers: true
    },

    dash8: {
        length: 57, body: 7, span: 52, sweep: 4, propellers: true
    },

    c130: {
        length: 54, body: 10, span: 62, sweep: 2, engines: 4, propellers: true
    },

    c17: {
        length: 59, body: 12, span: 62, sweep: 18, engines: 4
    },

    "small-turboprop": {
        length: 43, body: 6, span: 44, sweep: 4, propellers: true
    },

    // General and Business Aviation

    business: {
        length: 47, body: 6, span: 41, sweep: 15, rearEngines: true
    },

    light: {
        length: 39, body: 5, span: 44, sweep: 1, engines: 0, tailSpan: 17
    }
};

function polygon(points) {
    const path = new Path2D();

    points.forEach(([x, y], index) => {
        if (index === 0) {
            path.moveTo(x, y);
        } else {
            path.lineTo(x, y);
        }
    });

    path.closePath();

    return path;
}

function wing(span, y, sweep, chord, tipChord) {
    return polygon([
        [32, y],

        [32 - span / 2, y + sweep],
        [32 - span / 2, y + sweep + tipChord],

        [32, y + chord],

        [32 + span / 2, y + sweep + tipChord],
        [32 + span / 2, y + sweep]
    ]);
}

function buildAircraft(profile) {
    const {
        length = 54,
        body = 8,
        span = 50,
        sweep = 14,
        engines = 2,
        engineWidth = 5,
        tailSpan = 24,
        rearEngines = false,
        propellers = false
    } = profile;

    const nose = (64 - length) / 2;
    const tail = nose + length;
    const halfBody = body / 2;

    const wingY = nose + length * 0.38;

    const shapes = [
        wing(span, wingY, sweep, 15, 4),

        wing(tailSpan, tail - 13, 5, 8, 3)
    ];

    const enginePositions = engines === 4 ? [-0.34, -0.18, 0.18, 0.34] : engines === 2 ? [-0.22, 0.22] : [];

    for (const position of enginePositions) {
        const x = rearEngines ? 32 + Math.sign(position) * (halfBody + 3) : 32 + span * position;

        const y = rearEngines ? tail - 20 : wingY + sweep * Math.abs(position) * 2 - 4;

        const engine = new Path2D();

        engine.roundRect(x - engineWidth / 2, y, engineWidth, 12, 2);

        shapes.push(engine);

        if (propellers) {
            shapes.push(polygon([
                [x - 6, y],
                [x + 6, y],
                [x + 6, y + 2],
                [x - 6, y + 2]
            ]));
        }
    }

    const fuselage = new Path2D();

    fuselage.moveTo(32, nose);

    fuselage.bezierCurveTo(32 - halfBody, nose + 1, 32 - halfBody, nose + 6, 32 - halfBody, nose + 11);

    fuselage.lineTo(32 - halfBody, tail - 12);

    fuselage.quadraticCurveTo(32 - halfBody, tail - 4, 32, tail);

    fuselage.quadraticCurveTo(32 + halfBody, tail - 4, 32 + halfBody, tail - 12);

    fuselage.lineTo(32 + halfBody, nose + 11);

    fuselage.bezierCurveTo(32 + halfBody, nose + 6, 32 + halfBody, nose + 1, 32, nose);

    fuselage.closePath();

    shapes.push(fuselage);

    return shapes;
}

const specialPaths = {
    helicopter: "M32 5 Q24 5 24 17 L28 38 L30 52 L21 56 L21 60 L43 60 L43 56 L34 52 L36 38 L40 17 Q40 5 32 5 Z M4 24 L60 24 L60 28 L4 28 Z",

    "heavy-helicopter": "M25 5 L39 5 L40 56 L24 56 Z M3 15 L61 15 L61 19 L3 19 Z M3 44 L61 44 L61 48 L3 48 Z",

    fighter: "M32 2 L27 17 L27 24 L4 48 L26 42 L26 52 L18 60 L30 57 L32 62 L34 57 L46 60 L38 52 L38 42 L60 48 L37 24 L37 17 Z",

    "fighter-twin": "M32 2 L26 17 L24 26 L3 46 L23 42 L23 53 L16 60 L28 56 L28 62 L36 62 L36 56 L48 60 L41 53 L41 42 L61 46 L40 26 L38 17 Z",

    "delta-wing": "M32 2 L25 19 L5 48 L25 47 L25 56 L32 62 L39 56 L39 47 L59 48 L39 19 Z"
};

function registerImage(map, name, shapes) {
    const id = `vectorsky-aircraft-${name}`;

    if (map.hasImage(id)) {
        return;
    }

    const canvas = document.createElement("canvas");

    canvas.width = 96;
    canvas.height = 96;

    const context = canvas.getContext("2d");

    context.scale(1.5, 1.5);

    context.fillStyle = "#FFD34D";
    context.strokeStyle = "#202020";
    context.lineWidth = 2;
    context.lineJoin = "round";

    for (const shape of shapes) {
        context.stroke(shape);
    }

    for (const shape of shapes) {
        context.fill(shape);
    }

    map.addImage(id, context.getImageData(0, 0, 96, 96), {
        pixelRatio: 3
    });
}

export function registerAircraftIcons(map) {
    for (const [name, profile] of Object.entries(profiles)) {
        registerImage(map, name, buildAircraft(profile));
    }

    for (const [name, path] of Object.entries(specialPaths)) {
        registerImage(map, name, [new Path2D(path)]);
    }

    const unknown = new Path2D();

    unknown.arc(32, 32, 9, 0, Math.PI * 2);

    registerImage(map, "unknown", [unknown]);
}