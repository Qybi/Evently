---
name: Evently
description: A terminal sign system for running events, selling tickets and checking people in at the door.
colors:
  signal-yellow: "#FFCC00"
  sign-black: "#0B0B0B"
  panel-frame: "#1A1A1A"
  surface-grey: "#E6E6E6"
  white: "#FFFFFF"
  ink-on-yellow: "#3D3200"
  graphite: "#4D4D4D"
  rule-grey: "#D0D0D0"
  placeholder-grey: "#5C5C5C"
  black-hover: "#262626"
  row-hover: "#F4F4F4"
  changed-wash: "#FFF3C2"
  go-green: "#0B6B3A"
  stop-red: "#A3221A"
typography:
  monumental:
    fontFamily: "Atkinson Hyperlegible Next, sans-serif"
    fontSize: "clamp(48px, 7vw, 88px)"
    fontWeight: 800
    lineHeight: 0.9
    letterSpacing: "-0.03em"
    fontFeature: "tnum"
  verdict:
    fontFamily: "Atkinson Hyperlegible Next, sans-serif"
    fontSize: "64px"
    fontWeight: 800
    lineHeight: 0.92
    letterSpacing: "-0.02em"
  headline:
    fontFamily: "Atkinson Hyperlegible Next, sans-serif"
    fontSize: "clamp(28px, 4vw, 44px)"
    fontWeight: 800
    lineHeight: 1.05
    letterSpacing: "-0.01em"
  numeral:
    fontFamily: "Atkinson Hyperlegible Next, sans-serif"
    fontSize: "40px"
    fontWeight: 800
    lineHeight: 1
    letterSpacing: "-0.02em"
    fontFeature: "tnum"
  title:
    fontFamily: "Atkinson Hyperlegible Next, sans-serif"
    fontSize: "22px"
    fontWeight: 800
    lineHeight: 1.2
  item-title:
    fontFamily: "Atkinson Hyperlegible Next, sans-serif"
    fontSize: "20px"
    fontWeight: 800
    lineHeight: 1.2
  body:
    fontFamily: "Atkinson Hyperlegible Next, sans-serif"
    fontSize: "17px"
    fontWeight: 400
    lineHeight: 1.5
  meta:
    fontFamily: "Atkinson Hyperlegible Next, sans-serif"
    fontSize: "15px"
    fontWeight: 400
    lineHeight: 1.4
  label:
    fontFamily: "Atkinson Hyperlegible Next, sans-serif"
    fontSize: "14px"
    fontWeight: 700
    lineHeight: 1.3
  field-caption:
    fontFamily: "Atkinson Hyperlegible Next, sans-serif"
    fontSize: "12px"
    fontWeight: 700
    lineHeight: 1.3
  code:
    fontFamily: "Atkinson Hyperlegible Mono, monospace"
    fontSize: "14px"
    fontWeight: 500
    lineHeight: 1.4
rounded:
  sign: "2px"
spacing:
  xs: "8px"
  sm: "12px"
  md: "16px"
  lg: "20px"
  xl: "24px"
  2xl: "32px"
components:
  button-primary:
    backgroundColor: "{colors.sign-black}"
    textColor: "{colors.white}"
    typography: "{typography.label}"
    rounded: "{rounded.sign}"
    padding: "0 18px 0 0"
    height: "48px"
  button-primary-hover:
    backgroundColor: "{colors.black-hover}"
  button-secondary:
    backgroundColor: "{colors.white}"
    textColor: "{colors.sign-black}"
    rounded: "{rounded.sign}"
    padding: "0 16px"
    height: "48px"
  button-danger:
    backgroundColor: "{colors.white}"
    textColor: "{colors.stop-red}"
    rounded: "{rounded.sign}"
    padding: "0 16px"
    height: "48px"
  button-door:
    backgroundColor: "{colors.signal-yellow}"
    textColor: "{colors.sign-black}"
    rounded: "{rounded.sign}"
    height: "64px"
    width: "100%"
  input:
    backgroundColor: "{colors.white}"
    textColor: "{colors.sign-black}"
    rounded: "{rounded.sign}"
    padding: "0 14px"
    height: "48px"
  input-on-black:
    backgroundColor: "{colors.panel-frame}"
    textColor: "{colors.white}"
    typography: "{typography.code}"
    rounded: "{rounded.sign}"
    padding: "0 14px"
    height: "56px"
  chip:
    backgroundColor: "{colors.white}"
    textColor: "{colors.sign-black}"
    padding: "4px 10px 4px 8px"
  chip-ok:
    backgroundColor: "{colors.go-green}"
    textColor: "{colors.white}"
  chip-stop:
    backgroundColor: "{colors.stop-red}"
    textColor: "{colors.white}"
  chip-done:
    backgroundColor: "{colors.graphite}"
    textColor: "{colors.white}"
  chip-changed:
    backgroundColor: "{colors.signal-yellow}"
    textColor: "{colors.sign-black}"
  nav-tab:
    backgroundColor: "{colors.sign-black}"
    textColor: "{colors.rule-grey}"
    padding: "0 14px"
    height: "48px"
  nav-tab-active:
    textColor: "{colors.signal-yellow}"
  sign-band:
    backgroundColor: "{colors.signal-yellow}"
    textColor: "{colors.sign-black}"
    padding: "18px 24px"
  list-row:
    backgroundColor: "{colors.white}"
    textColor: "{colors.sign-black}"
    padding: "14px 20px"
  list-row-hover:
    backgroundColor: "{colors.row-hover}"
  list-row-changed:
    backgroundColor: "{colors.changed-wash}"
---

# Design System: Evently

## Overview

**Creative North Star: "The Well-Signed Terminal"**

Evently reads like the signage of a good airport or rail terminal. Every screen answers three questions in one yellow band before anything else: where you are, what is next, and what changed. Below the band, work happens on flat white panels laid on a grey concourse floor, framed by a black header that carries the module tabs. Nothing is decorative; every mark is either a sign, a piece of data, or a control.

The system is dense and legible rather than airy. Lists are rows, not cards; numbers are set monumentally and tabular so dates, counts and totals can be read from a distance. Every navigation item, panel header and state carries a line pictogram on a black inset square, the way terminal signs pair a symbol with a word. The door check-in screen is the system at full volume: a phone screen that answers a scan by filling edge to edge with the verdict.

The world explicitly rejects the event-ticketing category's image-card grid and purple SaaS chrome. The domain has no imagery, so the system has none: type, pictograms, colour fields and rules carry all of it.

**Key Characteristics:**
- One sticky signal-yellow sign band per screen: pictogram, page title, one-line context, a monumental number, and the screen's single primary action.
- Black chrome, grey floor, white work panels, 2px black strokes, 2px corners.
- Line pictograms (white 2px strokes on black squares) lead nav items, panels, statistics and buttons, always beside a word.
- Monumental tabular numerals for dates, counts and totals.
- State is a word, a pictogram and a border form, with colour as reinforcement only.
- Flat: no drop shadows, no gradients, no motion.

## Colors

A signage palette: one high-visibility yellow for wayfinding, a black-to-white neutral scale for structure, and two signal colours reserved for verdicts.

### Primary
- **Signal Yellow** (#FFCC00): the wayfinding colour. The sticky sign band, the active nav tab (text plus a 4px underline), the "next" panel beside a list, pictogram tiles inside primary buttons, the door's "Check ticket" button, the "Changed" chip, the "Already used" door verdict, text selection, and the focus ring on black. It never fills a work panel's body and never decorates.

### Neutral
- **Sign Black** (#0B0B0B): all body type, the top header, every panel and control stroke, primary buttons, pictogram insets, and the door screen ground.
- **Panel Frame** (#1A1A1A): controls that sit on black (the role selector, the door code input, the door's demo buttons).
- **Surface Grey** (#E6E6E6): the page floor under the white panels; also the Refunded chip fill.
- **White** (#FFFFFF): work panels, list rows, secondary buttons, inputs, and pictogram strokes on black.
- **Ink on Yellow** (#3D3200): secondary text (context lines, number captions) inside yellow surfaces, where grey would go muddy.
- **Graphite** (#4D4D4D): secondary text on white (meta lines, field captions, sample-data footnotes), strokes of controls on black, and the Completed / Sold out chip fill.
- **Rule Grey** (#D0D0D0): 1px dividers between list rows, inactive nav-tab text and muted text on black.
- **Placeholder Grey** (#5C5C5C): input placeholder text only.
- **Black Hover** (#262626): primary button hover.
- **Row Hover** (#F4F4F4): list row hover.
- **Changed Wash** (#FFF3C2): a list row that changed since the user last saw it; it stays until seen.

### Tertiary (signals)
- **Go Green** (#0B6B3A): Paid, Valid and checked-in states; the "Let in" door verdict ground.
- **Stop Red** (#A3221A): Canceled and invalid states; destructive button text and stroke; the "Not valid" door verdict ground.

### Named Rules
**The Wayfinding-Only Rule.** Signal yellow marks location, the next action, or something that needs attention now (changed, already used). If a yellow surface does not answer "where am I, what next, or what changed", it is the wrong colour.

**The Never-Colour-Alone Rule.** Every state carries a word and a pictogram, and pending or draft states carry a dashed border. Green and red reinforce a state; they never are the state.

## Typography

**Display Font:** Atkinson Hyperlegible Next (with sans-serif)
**Body Font:** Atkinson Hyperlegible Next (with sans-serif)
**Label/Mono Font:** Atkinson Hyperlegible Mono (with monospace), for ticket codes and ids only

**Character:** A humanist sans built for low vision and quick reading, which suits a screen read at a glance in a dark venue doorway. One family carries everything from 88px numerals to 12px captions; hierarchy comes from weight (800 against 400/700) and size, set in sentence case throughout.

### Hierarchy
- **Monumental** (800, clamp(48px, 7vw, 88px), 0.9, tabular): the sign band's number (next date, totals, counts). One per screen.
- **Verdict** (800, 64px, 0.92): the door screen's answer ("Let in", "Already used", "Not valid").
- **Headline** (800, clamp(28px, 4vw, 44px), 1.05): the sign band page title. One per screen, as the h1.
- **Numeral** (800, 40px, 1, tabular): date numerals in list rows; statistics values run it at 44px, the ticket stub at 26px.
- **Title** (800, 22px): panel headings. Sub-panel headings step down to 18–20px at 800.
- **Item title** (800, 20px): event and ticket names inside rows.
- **Body** (400, 17px, 1.5): descriptions and empty states, capped at 60–68ch.
- **Meta** (400, 15px): secondary lines under titles (place, category, availability), in graphite.
- **Label** (700, 14px): form labels and number captions; controls run the same weight at 15–16px.
- **Field caption** (700, 12px): field names inside the ticket stub (Date, Doors, Type), sentence case, graphite.
- **Code** (Mono 500, 14px): `tc_…` ticket codes, attendee and ticket ids; breaks anywhere.

### Named Rules
**The Monumental Number Rule.** Dates, counts and totals are set at 800 with tabular figures and negative tracking; they are the first thing read in a row or band.

**The Sentence-Case Rule.** No uppercase, no tracked-out labels. Signs speak in sentence case.

**The Mono-For-Codes Rule.** The mono face appears only on machine identifiers. Never use it for labels or decoration.

## Layout

A three-tier stack: a black header (64px brand row, the role's module tabs on the left, and on the right a language toggle, Cart with a yellow count pill for attendees, and Profile with the user's first name; there is no role switcher, the tabs follow the user's permissions), the sticky yellow sign band (18px 24px padding, 4px black bottom rule), and the main area on the grey floor (24px padding, 24px gaps, max-width 1440px centred).

The main area is a two-column split built from flex-wrap rather than breakpoints: the work column (flex-basis 560px, grows strongly) beside a side panel (flex-basis 320px, max-width 440px), which drops beneath the work column when space runs out. Forms cap at 420–620px; prose caps at 60–68ch. No media queries are used; components reflow intrinsically through wrapping and `clamp()` type.

Spacing runs on 8, 12, 16, 20 and 24px, with 32px for the phone verdict screen and showcase margins. List rows use 14px 20px; panel headers 14–16px 20px.

The door check-in is a separate phone layout (390 × 844): a compact yellow band with the live count, a dashed scan target that fills the remaining height, the code input, one full-width 64px action, and the verdict screen that replaces all of it.

## Elevation & Depth

Flat. There are no drop shadows, gradients or blurs. Depth is conveyed by colour fields and strokes: the black header sits above the yellow band, which sits above the grey floor, which holds white panels outlined in 2px sign black. The single `box-shadow` in the system is an inset 4px underline on the active nav tab, which is a rule, not elevation.

### Named Rules
**The Stroke-Not-Shadow Rule.** Separation is a 2px black stroke (panels, controls), a 2px dashed black rule (sections of a ticket stub), or a 1px rule-grey divider (rows). Never a shadow.

## Shapes

Near-square everything: a 2px radius on buttons, inputs, selects and pictogram tiles, and square panels and chips. Strokes are the form language: 2px solid black for panels, controls and chips; 4px solid black under the sign band and the showcase header; dashed borders for draft and pending states and for the perforation-like divisions of a ticket stub; a 3px dashed graphite frame for the phone scan target. Pictograms use square line caps on a 24-unit grid.

## Components

### Buttons
Signs you can press: square, heavy-stroked, never rounded or soft.
- **Shape:** near-square corners (2px), 48px minimum height, 2px sign-black stroke, label 700 16px.
- **Primary:** sign-black fill, white label, led by a 48px signal-yellow pictogram tile flush to the left edge (the arrow, plus, cart or check that names the action); 18px right padding. One action per screen, in the sign band or at the foot of the panel it submits.
- **Hover / Focus:** primary darkens to black hover; secondary gains a 1px inset ring, so the layout never shifts. Focus is a 3px sign-black outline at 2px offset (signal yellow on black surfaces). Disabled drops to 45% opacity.
- **Secondary:** white fill, sign-black stroke and label, 16px side padding; may lead with a 20px plain pictogram (Back).
- **Danger:** white fill, stop-red stroke and label (Cancel event).
- **Door button:** full width, 64px, 800 20px label, signal yellow on the scan screen; on a verdict it inverts the verdict colours.

### Chips
- **Style:** 700 13px, 2px stroke, 4px 10px 4px 8px padding, led by a 16px plain pictogram, square corners.
- **States:** Published (white, check), Draft and Pending/Issuing (white, dashed stroke, pencil or clock), Paid/Valid (go green, check), Canceled (stop red, x), Completed/Sold out (graphite), Refunded (surface grey, graphite stroke, back arrow), Changed (signal yellow, alert).

### Cards / Containers
- **Corner Style:** square.
- **Background:** white panels on the surface-grey floor; the next-ticket panel is signal yellow with a white stub inside it.
- **Shadow Strategy:** none (see Elevation & Depth).
- **Border:** 2px sign black; panel headings sit on a 2px black bottom rule.
- **Internal Padding:** 20px for panels; 14px 16px for stub sections.

### Inputs / Fields
- **Style:** white, 2px sign-black stroke, 2px radius, 48px high, 400 16px; label above at 700 14px with a 6px gap. Selects share the input style.
- **On black:** panel-frame fill, 2px white stroke (door code, 56px, mono) or 2px graphite stroke (40px).
- **Focus:** 3px outline at 2px offset, sign black on light, signal yellow on black.
- **Placeholder:** placeholder grey.

### Navigation
- **Style:** black header; tabs are 48px high, 700 15px, rule-grey text, each led by a 20px plain pictogram. Attendee tabs: Events, My tickets, Orders. Admin tabs: Events, Categories, Statistics. Door staff tabs: Check-in, Statistics. Cart and Profile sit at the right end, never in the tab strip.
- **Hover:** text turns white.
- **Active:** signal-yellow text with a 4px signal-yellow underline (inset).
- **Narrow screens:** the tab strip scrolls horizontally; the header controls wrap below.

### Sign Band (signature)
The system's signature. A sticky signal-yellow band under the header: a 72px black pictogram tile, the headline title with a 17px ink-on-yellow context line, a monumental number with a 14px caption only on the attendee Events screen (the next event's date; no other band carries a number), and the screen's single primary button. Its content changes per screen; its position and shape never do. A flash status bar (white, 2px black bottom rule, 32px pictogram, 700 16px) may sit directly beneath it to confirm an action.

### List Rows
Dense, full-width rows on a white panel: 14px 20px padding, 1px rule-grey dividers, a numeral column (date), a title column (item title plus meta), a facts column, and a state chip. Hover tints to row hover; a changed row holds the changed wash until seen.

### Pictogram Tile
A square tile with a line pictogram on a 24-unit grid (2px stroke, 2.5px for arrows, check, plus and x; square caps). Tones: black (sign black square, white stroke), yellow (signal yellow square, black stroke), white (white square, black stroke), plain (no square, current colour). The glyph is 60% of the tile. Sizes in use: 16 (chips), 20 (tabs, back), 36 (brand), 40 (statistics), 48 (button tiles), 72 (sign band), 96–128 (door).

### Door Verdict (signature)
On a phone, a scan result replaces the whole screen: a 128px pictogram, the verdict at 64px, a 22px detail line, the code in mono, and a full-width "Next ticket" button. Let in is go green with white type; Already used is signal yellow with black type; Not valid is stop red with white type. The region is announced assertively.

## Do's and Don'ts

### Do:
- **Do** give every screen exactly one sign band carrying a pictogram, a title, one context line and, when it exists, the screen's single primary action.
- **Do** lead every nav item, panel heading, statistic and primary button with a pictogram from the shared set, always beside a word.
- **Do** set dates, counts and totals at 800 weight with tabular figures.
- **Do** express every state as word + pictogram + border form (dashed for draft and pending), with green or red only as reinforcement.
- **Do** keep a changed row in the changed wash until the user has seen it, and show pending syncs as a dashed clock chip.
- **Do** use 2px sign-black strokes and 2px corners for every control and panel.
- **Do** label sample data as sample data in a 13px graphite footnote.

### Don't:
- **Don't** use signal yellow for decoration, panel bodies or emphasis that is not location, next action or attention.
- **Don't** add drop shadows, gradients, blur or rounded-pill shapes.
- **Don't** use image cards, hero imagery or purple SaaS chrome; the domain has no images.
- **Don't** set labels in uppercase or tracked-out small caps.
- **Don't** use the mono face for anything but codes and ids.
- **Don't** show a state with colour alone.
- **Don't** offer more than one distinct primary action (black, yellow-tiled) on a screen. The band may echo the panel's own submit (Place order, New event), never a second action.
