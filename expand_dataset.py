import csv, random, sys, os
from pathlib import Path

def expand_csv(input_path, output_path, target_rows=3000):
    rows = []
    with open(input_path, newline='', encoding='utf-8') as f:
        reader = csv.DictReader(f)
        headers = reader.fieldnames
        for r in reader:
            rows.append(r)
    if not rows:
        raise SystemExit('No rows in input CSV')

    out = []
    i = 0
    while len(out) < target_rows:
        base = rows[i % len(rows)].copy()
        text = base.get('text', '')
        # small perturbations
        if random.random() < 0.15:
            text = text + ' 🙂'
        if random.random() < 0.05:
            text = text.replace('não', 'nada')
        base['text'] = text
        if 'id' in base:
            base['id'] = str(len(out) + 1)
        out.append(base)
        i += 1

    with open(output_path, 'w', newline='', encoding='utf-8') as f:
        writer = csv.DictWriter(f, fieldnames=headers)
        writer.writeheader()
        for r in out:
            writer.writerow(r)

if __name__ == '__main__':
    input_csv = Path('Data/pergunta.csv')
    output_csv = Path('Data/pergunta_expanded.csv')
    rows = 3000
    if len(sys.argv) > 1:
        try:
            rows = int(sys.argv[1])
        except:
            pass
    print(f'Expanding {input_csv} -> {output_csv} with {rows} rows...')
    expand_csv(input_csv, output_csv, target_rows=rows)
    print('Done.')
