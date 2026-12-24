const aircraftPaths = {
    narrowbody: "M32 3 Q28 3 28 10 L28 25 L5 40 L5 45 L28 37 L29 53 L20 60 L20 63 L32 59 L44 63 L44 60 L35 53 L36 37 L59 45 L59 40 L36 25 L36 10 Q36 3 32 3 Z",

    widebody: "M32 2 Q26 2 26 10 L26 25 L2 43 L2 48 L26 38 L28 53 L17 60 L17 63 L32 59 L47 63 L47 60 L36 53 L38 38 L62 48 L62 43 L38 25 L38 10 Q38 2 32 2 Z",

    "four-engine": "M32 2 Q26 2 26 11 L26 25 L2 40 L2 47 L12 43 L12 50 L17 50 L17 41 L23 39 L23 46 L27 46 L28 53 L16 60 L16 63 L32 59 L48 63 L48 60 L36 53 L37 46 L41 46 L41 39 L47 41 L47 50 L52 50 L52 43 L62 47 L62 40 L38 25 L38 11 Q38 2 32 2 Z",

    turboprop: "M32 3 L28 9 L28 23 L4 23 L4 31 L15 32 L15 38 L20 38 L20 32 L28 33 L29 52 L20 57 L20 62 L32 58 L44 62 L44 57 L35 52 L36 33 L44 32 L44 38 L49 38 L49 32 L60 31 L60 23 L36 23 L36 9 Z",

    helicopter: "M32 5 Q24 5 24 17 L28 38 L30 52 L21 56 L21 60 L43 60 L43 56 L34 52 L36 38 L40 17 Q40 5 32 5 Z M4 24 L60 24 L60 28 L4 28 Z",

    fighter: "M32 2 L27 17 L27 24 L4 48 L26 42 L26 52 L18 60 L30 57 L32 62 L34 57 L46 60 L38 52 L38 42 L60 48 L37 24 L37 17 Z",

    light: "M32 3 L29 10 L29 24 L5 24 L5 31 L29 32 L30 53 L22 57 L22 61 L32 58 L42 61 L42 57 L34 53 L35 32 L59 31 L59 24 L35 24 L35 10 Z",

    generic: "M32 3 L28 13 L28 24 L6 40 L6 46 L28 37 L29 52 L20 59 L20 63 L32 59 L44 63 L44 59 L35 52 L36 37 L58 46 L58 40 L36 24 L36 13 Z"
};

export function registerAircraftIcons(map) {
    for (const [name, shape] of Object.entries(aircraftPaths)) {
        const id = `vectorsky-aircraft-${name}`;
        
        if (map.hasImage(id)) {
            continue;
        }
        
        const canvas = document.createElement("canvas");        
        canvas.width = 64;
        canvas.height = 64;
        
        const context = canvas.getContext("2d");
        
        if (!context) {
            continue;
        }
        
        const path = new Path2D(shape);

        context.fillStyle = "#FFD34D";
        context.strokeStyle = "#202020";
        context.lineWidth = 2;
        context.lineJoin = "round";

        context.fill(path);
        context.stroke(path);
        
        map.addImage(id, context.getImageData(0, 0, 64, 64), {
            pixelRatio: 2
        });
    }
    
    if (!map.hasImage("vectorsky-aircraft-unknown")) {
        const canvas = document.createElement("canvas");        
        canvas.width = 64;
        canvas.height = 64;
        
        const context = canvas.getContext("2d");
        context.beginPath();
        context.arc(32, 32, 9, 0, Math.PI * 2);
        context.fillStyle = "#FFD34D";
        context.fill();

        context.strokeStyle = "#202020";
        context.lineWidth = 2;
        context.stroke();
        
        map.addImage("vectorsky-aircraft-unknown", context.getImageData(0, 0, 64, 64), {
            pixelRatio: 2
        });
        
    }
}