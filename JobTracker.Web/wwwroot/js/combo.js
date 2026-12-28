/*
 * Searchable select ("combobox").
 * Add data-combo to any <select> and it becomes a type-to-search list.
 * The real <select> stays in the page (hidden), so model binding, validation
 * messages and any code listening for its "change" event keep working.
 *
 * Optional attributes on the select:
 *   data-combo-placeholder="Search companies…"
 *   data-combo-empty="No company matches"
 *   data-combo-add-url="/Companies/Create"   data-combo-add-text="Add a new company"
 *
 * If a script changes the options or the disabled state of the <select>, it should
 * dispatch a "combo:refresh" event on it so the visible box picks up the change.
 *
 * An option with value "" or "0" is treated as "nothing selected".
 */
(function () {
    'use strict';

    function norm(text) { return (text || '').toLowerCase(); }

    function init(select) {
        if (select.dataset.comboReady) return;
        select.dataset.comboReady = '1';

        var baseId = select.id || ('combo' + Math.random().toString(36).slice(2, 8));
        var listId = baseId + '_list';
        var emptyText = select.dataset.comboEmpty || 'No matches';
        var addUrl = select.dataset.comboAddUrl || '';
        var addText = select.dataset.comboAddText || 'Add new';

        var wrap = document.createElement('div');
        wrap.className = 'combo';

        var input = document.createElement('input');
        input.type = 'text';
        input.id = baseId + '_combo';
        input.className = 'form-control combo-input';
        input.placeholder = select.dataset.comboPlaceholder || 'Search…';
        input.autocomplete = 'off';
        input.spellcheck = false;
        input.setAttribute('role', 'combobox');
        input.setAttribute('aria-expanded', 'false');
        input.setAttribute('aria-controls', listId);
        input.setAttribute('aria-autocomplete', 'list');

        var clear = document.createElement('button');
        clear.type = 'button';
        clear.className = 'combo-clear';
        clear.setAttribute('aria-label', 'Clear selection');
        clear.textContent = '×';
        clear.hidden = true;

        var list = document.createElement('ul');
        list.id = listId;
        list.className = 'combo-list';
        list.setAttribute('role', 'listbox');
        list.hidden = true;

        wrap.appendChild(input);
        wrap.appendChild(clear);
        wrap.appendChild(list);

        select.classList.add('combo-native');
        select.tabIndex = -1;
        select.setAttribute('aria-hidden', 'true');
        select.insertAdjacentElement('afterend', wrap);

        // Clicking the <label> should focus the visible box, not the hidden select.
        if (select.id) {
            var label = document.querySelector('label[for="' + select.id + '"]');
            if (label) label.setAttribute('for', input.id);
        }

        var items = [];
        function readItems() {
            items = Array.prototype.slice.call(select.options)
                .filter(function (o) { return o.value && o.value !== '0'; })
                .map(function (o) { return { value: o.value, text: o.text.trim() }; });
        }
        readItems();

        // Give the visible box the same accessible name as the hidden select.
        if (select.getAttribute('aria-label')) input.setAttribute('aria-label', select.getAttribute('aria-label'));

        var shown = [];
        var active = -1;
        var isOpen = false;

        function selectedItem() {
            return items.find(function (i) { return i.value === select.value; });
        }

        function syncInput() {
            input.disabled = select.disabled;
            var s = selectedItem();
            input.value = s ? s.text : '';
            clear.hidden = !s || select.disabled;
        }

        function fireChange() {
            select.dispatchEvent(new Event('change', { bubbles: true }));
        }

        function markActive(scroll) {
            var options = list.querySelectorAll('[role="option"]');
            options.forEach(function (li, idx) {
                var on = idx === active;
                li.classList.toggle('is-active', on);
                if (on) {
                    input.setAttribute('aria-activedescendant', li.id);
                    if (scroll) li.scrollIntoView({ block: 'nearest' });
                }
            });
            if (active < 0) input.removeAttribute('aria-activedescendant');
        }

        function render(filter) {
            var terms = norm(filter).split(/\s+/).filter(Boolean);
            shown = items.filter(function (i) {
                return terms.every(function (t) { return norm(i.text).indexOf(t) !== -1; });
            });

            list.replaceChildren();
            shown.forEach(function (item, idx) {
                var li = document.createElement('li');
                li.id = listId + '_' + idx;
                li.setAttribute('role', 'option');
                li.setAttribute('aria-selected', String(item.value === select.value));
                li.dataset.index = String(idx);
                li.textContent = item.text;
                list.appendChild(li);
            });

            if (!shown.length) {
                var none = document.createElement('li');
                none.className = 'combo-empty';
                none.setAttribute('role', 'presentation');
                none.textContent = emptyText;
                if (addUrl) {
                    var a = document.createElement('a');
                    a.href = addUrl;
                    a.textContent = addText;
                    none.appendChild(document.createElement('br'));
                    none.appendChild(a);
                }
                list.appendChild(none);
            }

            if (!shown.length) active = -1;
            else if (terms.length) active = 0;
            else active = Math.max(0, shown.findIndex(function (i) { return i.value === select.value; }));
            markActive(true);
        }

        function openList() {
            if (isOpen || select.disabled) return;
            isOpen = true;
            list.hidden = false;
            input.setAttribute('aria-expanded', 'true');
            render('');
        }

        function closeList() {
            isOpen = false;
            list.hidden = true;
            input.setAttribute('aria-expanded', 'false');
            input.removeAttribute('aria-activedescendant');
        }

        function choose(item) {
            select.value = item.value;
            syncInput();
            closeList();
            fireChange();
        }

        function clearSelection() {
            select.value = '0';
            if (select.value !== '0') select.selectedIndex = 0;
            syncInput();
            fireChange();
        }

        input.addEventListener('focus', function () {
            openList();
            input.select();
        });
        input.addEventListener('click', openList);

        input.addEventListener('input', function () {
            if (!isOpen) openList();
            render(input.value);
        });

        input.addEventListener('keydown', function (e) {
            if (e.key === 'ArrowDown') {
                e.preventDefault();
                if (!isOpen) { openList(); return; }
                if (shown.length) { active = Math.min(active + 1, shown.length - 1); markActive(true); }
            } else if (e.key === 'ArrowUp') {
                e.preventDefault();
                if (!isOpen) { openList(); return; }
                if (shown.length) { active = Math.max(active - 1, 0); markActive(true); }
            } else if (e.key === 'Enter') {
                if (isOpen) {
                    e.preventDefault();
                    if (active >= 0 && shown[active]) choose(shown[active]);
                }
            } else if (e.key === 'Escape') {
                if (isOpen) { e.preventDefault(); closeList(); syncInput(); }
            } else if (e.key === 'Tab') {
                closeList();
            }
        });

        input.addEventListener('blur', function () {
            if (input.value.trim() === '' && select.value !== '0' && select.value !== '') {
                clearSelection();
            }
            closeList();
            syncInput();
        });

        // Keep focus in the text box while the list is clicked.
        list.addEventListener('mousedown', function (e) {
            var li = e.target.closest('[role="option"]');
            if (li) {
                e.preventDefault();
                choose(shown[Number(li.dataset.index)]);
            }
        });

        clear.addEventListener('click', function () {
            clearSelection();
            input.focus();
        });

        select.addEventListener('change', syncInput);

        // Pages that fill the <select> with new options (or enable/disable it) call:
        //   select.dispatchEvent(new Event('combo:refresh'))
        select.addEventListener('combo:refresh', function () {
            readItems();
            syncInput();
            if (isOpen) render(input.value);
        });
        syncInput();
    }

    function initAll() {
        document.querySelectorAll('select[data-combo]').forEach(init);
    }

    window.Combo = { init: init, initAll: initAll };

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initAll);
    } else {
        initAll();
    }
})();